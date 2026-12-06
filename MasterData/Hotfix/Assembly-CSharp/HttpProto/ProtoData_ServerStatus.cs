using System;

namespace HttpProto;

[Serializable]
public class ProtoData_ServerStatus
{
	public int id;

	public int server_id;

	public string server_name;

	public int status;

	public int customize_status;

	public string notice;

	public string gs_http;

	public int show_type;

	public long updated_at;

	public string version;

	public string res_version;

	public string res_addr;

	public string res_version_and;

	public string res_addr_and;

	public string gate_addr;

	public string target_version;

	public string target_url;

	public int region;

	public string cdn;

	public string control;

	public int timezoneOffset;

	public string target_url_client_real;
}
