using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Dispatch_entry
{
	public string id;

	public int[] cond_list;

	public int ext_rewards_indx;

	public int seat;

	public int dispatchId;
}
