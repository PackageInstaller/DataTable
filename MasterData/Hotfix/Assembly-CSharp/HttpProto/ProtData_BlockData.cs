using System;

namespace HttpProto;

[Serializable]
public class ProtData_BlockData
{
	public int user_id;

	public int block_type;

	public int block_expired_at;

	public string block_message;

	public int created_at;
}
