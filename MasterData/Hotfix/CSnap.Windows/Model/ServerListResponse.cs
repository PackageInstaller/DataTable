using System;
using System.Collections.Generic;

namespace Model;

[Serializable]
public class ServerListResponse
{
	public int code;

	public List<ServerInfo> server_list;

	public string announce_addr;

	public string face_image_addr;

	public string carouse_image_addr;
}
