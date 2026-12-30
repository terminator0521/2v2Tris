**Client Needs:**



* username
* id
* player reference



**Server Needs:**



* container of clients (can be managed by riptide maybe)
* the riptide server
* the local ip of the device the server will be running on
* states - they will all share the same ways of messaging to each client

  * menu state
  * game state
  * gameover state



**Client-server access:**



Clients will have to go through a process in order to enter the server.

This process begins with no game client or riptide client object:

1. enter port and IP along with a username

   1. if username is taken or IP is incorrect, game will produce an error
2. on success, the game will create a game client that owns a riptide client
3. the riptide client will then connect to a corresponding riptide server.



**Server management:**



the server will manage the game in the following ways

* user management

  * the riptide server will send a riptide message to each player when it senses an update
  * it will also receive player update info and update accordingly
* game management

  * it will receive player attacks and send lines accordingly through messages

