using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgBuff
{
	private string _Icon_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Describe { get; private set; }

	public string Icon { get; private set; }

	public int SpBuff { get; private set; }

	public int Range { get; private set; }

	public int Duration { get; private set; }

	public int MaxNum { get; private set; }

	public IReadOnlyList<int> Tag { get; private set; }

	public bool NotDispel { get; private set; }

	public bool DeathPersist { get; private set; }

	public int Group { get; private set; }

	public int Type { get; private set; }

	public int TypePriiority { get; private set; }

	public int AddType { get; private set; }

	public IReadOnlyList<int> Effect { get; private set; }

	public int DotType { get; private set; }

	public int DotExecute { get; private set; }

	public IReadOnlyList<int> Dot { get; private set; }

	public int DotCache { get; private set; }

	public int DeadDispel { get; private set; }

	public int EffectAudio { get; private set; }

	public IReadOnlyList<string> PreviewEffectView { get; private set; }

	public IReadOnlyList<string> EffectView { get; private set; }

	public bool EffectLoop { get; private set; }

	public bool NoEffectScale { get; private set; }

	public int EffectType { get; private set; }

	public int EffectDummy { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/05_Images/Sprite/Icon_Buff/" + Icon + ".png");

	private CfgBuff(ByteBuf _buf, _TbCommonBuff _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Describe = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		Icon = _commonData._field0.get_Item(index);
		SpBuff = _buf.ReadInt();
		Range = _buf.ReadInt();
		Duration = _buf.ReadInt();
		MaxNum = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		Tag = _commonData._field1.get_Item(index2);
		NotDispel = _buf.ReadBool();
		DeathPersist = _buf.ReadBool();
		Group = _buf.ReadInt();
		Type = _buf.ReadInt();
		TypePriiority = _buf.ReadInt();
		AddType = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		Effect = _commonData._field2.get_Item(index3);
		DotType = _buf.ReadInt();
		DotExecute = _buf.ReadInt();
		int index4 = _buf.ReadInt() - 1;
		Dot = _commonData._field3.get_Item(index4);
		DotCache = _buf.ReadInt();
		DeadDispel = _buf.ReadInt();
		EffectAudio = _buf.ReadInt();
		int index5 = _buf.ReadInt() - 1;
		PreviewEffectView = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		EffectView = _commonData._field5.get_Item(index6);
		EffectLoop = _buf.ReadBool();
		NoEffectScale = _buf.ReadBool();
		EffectType = _buf.ReadInt();
		EffectDummy = _buf.ReadInt();
	}

	internal static CfgBuff DeserializeCfgBuff(ByteBuf _buf, _TbCommonBuff _commonData)
	{
		return new CfgBuff(_buf, _commonData);
	}
}
