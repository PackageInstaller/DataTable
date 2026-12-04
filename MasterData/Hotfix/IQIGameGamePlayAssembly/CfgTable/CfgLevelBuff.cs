using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgLevelBuff
{
	private string _Icon_fullPath;

	private string _EffectAsset_fullPath;

	public int Id { get; private set; }

	private string Remark { get; set; }

	public string Name { get; private set; }

	public string Icon { get; private set; }

	public string Describe { get; private set; }

	public string InterestDescribe { get; private set; }

	public int ShowType { get; private set; }

	public int CoverType { get; private set; }

	public int CoverPriority { get; private set; }

	public int Duration { get; private set; }

	public int MaxStack { get; private set; }

	public int TriggerType { get; private set; }

	public int TriggerInverval { get; private set; }

	public int TriggerCondition { get; private set; }

	public int TriggerProbability { get; private set; }

	public int TriggerPriority { get; private set; }

	public int TriggerMaxNumber { get; private set; }

	public IReadOnlyList<int> Service { get; private set; }

	public int SpeedRatio { get; private set; }

	public string EffectAsset { get; private set; }

	public bool IsSave { get; private set; }

	public bool Invisible { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/Icon_Buff/" + Icon + ".png");

	public string EffectAsset_fullPath => _EffectAsset_fullPath ?? (_EffectAsset_fullPath = "Res/03_Prefabs/Effect/Buff_Effect/" + EffectAsset + ".prefab");

	private CfgLevelBuff(ByteBuf _buf, _TbCommonLevelBuff _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		Describe = TableCenter.GetI18NText(_buf.ReadInt());
		InterestDescribe = TableCenter.GetI18NText(_buf.ReadInt());
		ShowType = _buf.ReadInt();
		CoverType = _buf.ReadInt();
		CoverPriority = _buf.ReadInt();
		Duration = _buf.ReadInt();
		MaxStack = _buf.ReadInt();
		TriggerType = _buf.ReadInt();
		TriggerInverval = _buf.ReadInt();
		TriggerCondition = _buf.ReadInt();
		TriggerProbability = _buf.ReadInt();
		TriggerPriority = _buf.ReadInt();
		TriggerMaxNumber = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		Service = _commonData._field1.get_Item(index2);
		SpeedRatio = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		EffectAsset = _commonData._field2.get_Item(index3);
		IsSave = _buf.ReadBool();
		Invisible = _buf.ReadBool();
	}

	internal static CfgLevelBuff DeserializeCfgLevelBuff(ByteBuf _buf, _TbCommonLevelBuff _commonData)
	{
		return new CfgLevelBuff(_buf, _commonData);
	}
}
