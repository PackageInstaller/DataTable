using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ResourceContainer : ContainerBase
{
	public const string KEY = "refresh_resource_info";

	private Dictionary<int, ResourceModel> _modelIdDic;

	public override string Key
	{
		[CompilerGenerated]
		get
		{
			return "refresh_resource_info";
		}
	}

	public event Action<ResourceModel> OnChanged;

	public ResourceContainer()
	{
		_modelIdDic = new Dictionary<int, ResourceModel>();
	}

	public override void RefreshModel(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			string key = item.Key;
			Dictionary<string, object> dictionary2 = item.Value as Dictionary<string, object>;
			if (int.Parse(dictionary2.get_Item("r_type").ToString()) != 1)
			{
				ResourceModel resourceModel = new ResourceModel();
				resourceModel.r_type = int.Parse(dictionary2.get_Item("r_type").ToString());
				resourceModel.r_id = int.Parse(dictionary2.get_Item("r_id").ToString());
				resourceModel.r_num = long.Parse(dictionary2.get_Item("r_num").ToString());
				_modelIdDic.set_Item(resourceModel.r_id, resourceModel);
				ResourceModel resourceModel2 = new ResourceModel();
				resourceModel2.r_type = resourceModel.r_type;
				resourceModel2.r_id = resourceModel.r_id;
				resourceModel2.r_num = resourceModel.r_num;
				if (OnChanged != null)
				{
					OnChanged(resourceModel2);
				}
			}
		}
	}

	public Dictionary<int, ResourceModel> GetAllResDic()
	{
		return _modelIdDic;
	}

	public ResourceModel GetResById(int id, bool fwzNeedSift = false)
	{
		if (id == 4003 && !fwzNeedSift)
		{
			ResourceModel resourceModel = new ResourceModel();
			resourceModel.r_id = 4003;
			resourceModel.r_type = 4;
			resourceModel.r_num = LocalPlayer.inst.model.recharge_awz + LocalPlayer.inst.model.free_awz;
			return resourceModel;
		}
		if (id == 4003 && fwzNeedSift)
		{
			ResourceModel resourceModel2 = new ResourceModel();
			resourceModel2.r_id = 4003;
			resourceModel2.r_type = 4;
			resourceModel2.r_num = LocalPlayer.inst.model.recharge_awz;
			return resourceModel2;
		}
		if (id == 4008)
		{
			ResourceModel resourceModel3 = new ResourceModel();
			resourceModel3.r_id = 4008;
			resourceModel3.r_type = 4;
			resourceModel3.r_num = LocalPlayer.inst.model.free_awz;
			return resourceModel3;
		}
		if (_modelIdDic.ContainsKey(id))
		{
			return _modelIdDic.get_Item(id);
		}
		return new ResourceModel();
	}

	public bool CheckResEnoughById(int id, int count)
	{
		if (id == 4003)
		{
			if (LocalPlayer.inst.model.free_awz + LocalPlayer.inst.model.recharge_awz < count)
			{
				return false;
			}
			return true;
		}
		if (!_modelIdDic.ContainsKey(id))
		{
			return false;
		}
		if (_modelIdDic.get_Item(id).r_num >= count)
		{
			return true;
		}
		return false;
	}
}
