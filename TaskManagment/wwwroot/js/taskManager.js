const connection = new signalR.HubConnectionBuilder()
    .withUrl("/taskHub")
    .build();

connection.on("ReceiveTaskUpdate", task => {
    const taskList = document.getElementById("taskList");
    const taskItem = document.createElement("div");
    taskItem.textContent = `${task.title}: ${task.description}`;
    taskList.appendChild(taskItem);
});

connection.start().catch(err => console.error(err.toString()));

document.getElementById("addTaskButton").addEventListener("click", () => {
    const title = document.getElementById("taskTitle").value;
    const description = document.getElementById("taskDescription").value;

    const task = { title, description, isCompleted: false };
    fetch("/Home/AddTask", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(task)
    });
});