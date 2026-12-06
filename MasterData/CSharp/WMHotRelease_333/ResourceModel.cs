using System.Collections.Generic;

public class ResourceModel : ModelBase
{
	public int r_type;

	public int r_id;

	public long r_num;

	public ResourceModel()
	{
		r_type = -1;
		r_id = -1;
		r_num = 0L;
	}

	public override void Load(object item)
	{
		Dictionary<string, object> dic = item as Dictionary<string, object>;
		r_type = LogicUtils.TryGetValue<int>(dic, "r_type");
		r_id = LogicUtils.TryGetValue<int>(dic, "r_id");
		r_num = LogicUtils.TryGetValue<long>(dic, "r_num");
	}
}
