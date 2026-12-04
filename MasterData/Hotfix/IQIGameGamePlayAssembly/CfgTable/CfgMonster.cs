using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgMonster
{
	private string _EntityAsset_fullPath;

	private string _UIModel_fullPath;

	private string _MonsterPrefab_fullPath;

	private string _MonsterHeadIcon_fullPath;

	private string _ActionBarHeadPrefab_fullPath;

	private string _InActionHeadIcon_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public int EntityType { get; private set; }

	public string EntityAsset { get; private set; }

	public string UIModel { get; private set; }

	public float InfoScale { get; private set; }

	public IReadOnlyList<float> InfoPosition { get; private set; }

	public float EffectScale { get; private set; }

	public string BornTL { get; private set; }

	public string DieTL { get; private set; }

	public int Radius { get; private set; }

	public string BattleHeadIcon { get; private set; }

	public string ActionBarHeadPrefab { get; private set; }

	public string InActionHeadIcon { get; private set; }

	public bool IsBoss { get; private set; }

	public bool IsWarning { get; private set; }

	public IReadOnlyList<int> Skill { get; private set; }

	public IReadOnlyList<int> WeakType { get; private set; }

	public string AI { get; private set; }

	public string Diglog { get; private set; }

	public IReadOnlyList<int> BattleBubbleGroup { get; private set; }

	public IReadOnlyList<int> SideAngle { get; private set; }

	public IReadOnlyList<int> BackAngle { get; private set; }

	public IReadOnlyList<int> SkillCondition { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> SkillOrder { get; private set; }

	public string MonsterHeadIcon { get; private set; }

	public string HpUI { get; private set; }

	public string MonsterPrefab { get; private set; }

	public int LevelSpeDropID { get; private set; }

	public int BossBgm { get; private set; }

	public string EntityAsset_fullPath => _EntityAsset_fullPath ?? (_EntityAsset_fullPath = "Res/03_Prefabs/Entity/" + EntityAsset + "/mb_" + EntityAsset + ".prefab");

	public string UIModel_fullPath => _UIModel_fullPath ?? (_UIModel_fullPath = "Res/03_Prefabs/Entity/" + UIModel + "/mu_" + UIModel + ".prefab");

	public string MonsterPrefab_fullPath => _MonsterPrefab_fullPath ?? (_MonsterPrefab_fullPath = "Res/03_Prefabs/UI/MonsterPrefab/" + MonsterPrefab);

	public string MonsterHeadIcon_fullPath => _MonsterHeadIcon_fullPath ?? (_MonsterHeadIcon_fullPath = "Res/05_Images/Sprite/Icon_MonsterHead/" + MonsterHeadIcon);

	public string ActionBarHeadPrefab_fullPath => _ActionBarHeadPrefab_fullPath ?? (_ActionBarHeadPrefab_fullPath = "Res/03_Prefabs/UI/UIBattleHead/Monster/" + ActionBarHeadPrefab);

	public string InActionHeadIcon_fullPath => _InActionHeadIcon_fullPath ?? (_InActionHeadIcon_fullPath = "Res/03_Prefabs/UI/UIBattleHead/Monster/" + InActionHeadIcon);

	private CfgMonster(ByteBuf _buf, _TbCommonMonster _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		EntityType = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		EntityAsset = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		UIModel = _commonData._field1.get_Item(index2);
		InfoScale = _buf.ReadFloat();
		int index3 = _buf.ReadInt() - 1;
		InfoPosition = _commonData._field2.get_Item(index3);
		EffectScale = _buf.ReadFloat();
		int index4 = _buf.ReadInt() - 1;
		BornTL = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		DieTL = _commonData._field4.get_Item(index5);
		Radius = _buf.ReadInt();
		int index6 = _buf.ReadInt() - 1;
		BattleHeadIcon = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		ActionBarHeadPrefab = _commonData._field6.get_Item(index7);
		int index8 = _buf.ReadInt() - 1;
		InActionHeadIcon = _commonData._field7.get_Item(index8);
		IsBoss = _buf.ReadBool();
		IsWarning = _buf.ReadBool();
		int index9 = _buf.ReadInt() - 1;
		Skill = _commonData._field8.get_Item(index9);
		int index10 = _buf.ReadInt() - 1;
		WeakType = _commonData._field9.get_Item(index10);
		int index11 = _buf.ReadInt() - 1;
		AI = _commonData._field10.get_Item(index11);
		Diglog = TableCenter.GetI18NText(_buf.ReadInt());
		int index12 = _buf.ReadInt() - 1;
		BattleBubbleGroup = _commonData._field11.get_Item(index12);
		int index13 = _buf.ReadInt() - 1;
		SideAngle = _commonData._field12.get_Item(index13);
		int index14 = _buf.ReadInt() - 1;
		BackAngle = _commonData._field13.get_Item(index14);
		int index15 = _buf.ReadInt() - 1;
		SkillCondition = _commonData._field14.get_Item(index15);
		int index16 = _buf.ReadInt() - 1;
		SkillOrder = _commonData._field15.get_Item(index16);
		int index17 = _buf.ReadInt() - 1;
		MonsterHeadIcon = _commonData._field16.get_Item(index17);
		int index18 = _buf.ReadInt() - 1;
		HpUI = _commonData._field17.get_Item(index18);
		int index19 = _buf.ReadInt() - 1;
		MonsterPrefab = _commonData._field18.get_Item(index19);
		LevelSpeDropID = _buf.ReadInt();
		BossBgm = _buf.ReadInt();
	}

	internal static CfgMonster DeserializeCfgMonster(ByteBuf _buf, _TbCommonMonster _commonData)
	{
		return new CfgMonster(_buf, _commonData);
	}
}
