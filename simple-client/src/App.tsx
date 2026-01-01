import React, { useEffect, useState } from "react";       // "import" brings features from another library or file into current file.        
// Here, we are importing React and two hooks: useEffect(run code when the page loads) and useState(Store data).  

type User = {       //"type" is a TypeScript feature that defines a custom data structure(Shape of data). Here, we define a "User" type with "id" and "name" properties.
  id: number;
  name: string;      // A user has an id (number) and a name (String)
};

function App() {                                          // This is the main function component of our React application.
  const [message, setMessage] = useState("");             // Simply, Create a variable to store the API message.       message - A state variiable to store the message from the API.Initially, Its an empty string (API Message)  //setMessage - A function to update the message state variable.
  const [users, setUsers] = useState<User[]>([]);         // Simply, Create a varisable to store the list of users from the API.    users - A state variable to store the list of users from the API. Initially, it's an empty array. // setUsers - A function to update the users state variable.

  useEffect(() => {                                       // useEffect is a React hook that runs the code inside it when the component loads (like on page load).
    fetch("http://localhost:5092/api/hello")              // fetch is a Built -in browser function , used to call APIs
      .then(res => res.json())                            // .then is used to handle the response from the fetch call. Here, we convert the API response to JSON format.    res = response from the Server          Simply, This converts the API response to readable data (JSON format). 
      .then(data => {                                     //data = response from the server in JSON format
        console.log("HELLO API RESPONSE:", data);
        setMessage(data.message);                         // stores message in state variable 
      })
      .catch(err => console.error("HELLO ERROR:", err));  //Runs if there is an error during the fetch call and logs the error to the console. 

    fetch("http://localhost:5092/api/users")
      .then(res => res.json())
      .then(data => {
        console.log("USERS API RESPONSE:", data);
        setUsers(data);
      })
      .catch(err => console.error("USERS ERROR:", err));
  }, []);



  return (                                //The return statement defines what the component will display on the screen
    <div style={{ padding: "20px" }}>
      <h2>Message from API:</h2>
      <p>{message}</p>

      <h2>Users:</h2>
      <ul>
        {users.map(user => (
          <li key={user.id}>{user.name}</li>
        ))}
      </ul>
    </div>
  );
}

export default App;      //Makes the App component avilable for use in other psrts of the application
