using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSkin
{
	private string _PortraitIcon_fullPath;

	private string _UIModel_fullPath;

	private string _ActionBarHeadPrefab_fullPath;

	private string _InActionHeadIcon_fullPath;

	private string _BattleStateHeadIcon_fullPath;

	private string _BattleModel_fullPath;

	private string _HeadIcon_fullPath;

	private string _FormationHeadIcon_fullPath;

	private string _FormationPortraitIcon_fullPath;

	private string _FateTrajectoryImage_fullPath;

	private string _LittleStoryHeadIcon_fullPath;

	private string _BattleHalfBody_fullPath;

	private string _MiniL2D_fullPath;

	private string _UIHeroEvolutionPop_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Desc { get; private set; }

	public int UnlockBasis { get; private set; }

	public int SoulId { get; private set; }

	public int HeroId { get; private set; }

	public int MaleSkin { get; private set; }

	public bool IsHide { get; private set; }

	public bool IsHideInSignBoardGirl { get; private set; }

	public SkinType Type { get; private set; }

	public int Radius { get; private set; }

	public float EffectScale { get; private set; }

	public bool IsGeneral { get; private set; }

	public int ActiveDuration { get; private set; }

	public IReadOnlyList<int> RepeatCompensation { get; private set; }

	public int Model { get; private set; }

	public string BattleModel { get; private set; }

	public string WidgetEntityAsset { get; private set; }

	public int DefaultSmallPet { get; private set; }

	public int SmallPetPoint { get; private set; }

	public string GainWay { get; private set; }

	public string HeadIcon { get; private set; }

	public string LittleStoryHeadIcon { get; private set; }

	public string FormationHeadIcon { get; private set; }

	public string FormationPortraitIcon { get; private set; }

	public string FateTrajectoryImage { get; private set; }

	public string PortraitIcon { get; private set; }

	public string BattleStateHeadIcon { get; private set; }

	public string BattleHalfBody { get; private set; }

	public string UIHeroEvolutionPop { get; private set; }

	public string CircleHeadIcon { get; private set; }

	public string TeamBarHeadIcon { get; private set; }

	public string PortraitStaticPrefab { get; private set; }

	public string UIModel { get; private set; }

	public string MiniL2D { get; private set; }

	public int UnlockCV { get; private set; }

	public int MallItemId { get; private set; }

	public IReadOnlyList<string> Channels { get; private set; }

	public IReadOnlyList<string> InvisibleChannels { get; private set; }

	public int NoticeId { get; private set; }

	public string DressUnlockShow { get; private set; }

	public int StoryNpcId { get; private set; }

	public int Uni2DModelGirl { get; private set; }

	public int Uni2DModelKanban { get; private set; }

	public string BornTL { get; private set; }

	public string ActionBarHeadIcon { get; private set; }

	public string ActionBarHeadPrefab { get; private set; }

	public string InActionHeadIcon { get; private set; }

	public int BattleWinCV { get; private set; }

	public int BattleDefeatCV { get; private set; }

	public IReadOnlyList<int> BattleBubbleGroup { get; private set; }

	public IReadOnlyList<int> BattleBubbleHeroIn { get; private set; }

	public IReadOnlyList<int> BattleBubbleSkill { get; private set; }

	public IReadOnlyList<int> BattleBubbleHeroMove { get; private set; }

	public string PortraitIcon_fullPath => _PortraitIcon_fullPath ?? (_PortraitIcon_fullPath = "Res/05_Images/Sprite/UIHeroHalfBody/" + PortraitIcon);

	public string UIModel_fullPath => _UIModel_fullPath ?? (_UIModel_fullPath = "Res/02_Character/" + UIModel + "/mu_" + UIModel + ".prefab");

	public string ActionBarHeadPrefab_fullPath => _ActionBarHeadPrefab_fullPath ?? (_ActionBarHeadPrefab_fullPath = "Res/03_Prefabs/UI/UIBattleHead/Hero/" + ActionBarHeadPrefab);

	public string InActionHeadIcon_fullPath => _InActionHeadIcon_fullPath ?? (_InActionHeadIcon_fullPath = "Res/03_Prefabs/UI/UIBattleHead/Hero/" + InActionHeadIcon);

	public string BattleStateHeadIcon_fullPath => _BattleStateHeadIcon_fullPath ?? (_BattleStateHeadIcon_fullPath = "Res/05_Images/Sprite/Icon_BattleStateHeadIcon/" + BattleStateHeadIcon);

	public string BattleModel_fullPath => _BattleModel_fullPath ?? (_BattleModel_fullPath = "Res/02_Character/" + BattleModel + "/mb_" + BattleModel + ".prefab");

	public string HeadIcon_fullPath => _HeadIcon_fullPath ?? (_HeadIcon_fullPath = "Res/05_Images/Sprite/Icon_HeroHead/" + HeadIcon);

	public string FormationHeadIcon_fullPath => _FormationHeadIcon_fullPath ?? (_FormationHeadIcon_fullPath = "Res/05_Images/Sprite/UIHeroFormationHead/" + FormationHeadIcon);

	public string FormationPortraitIcon_fullPath => _FormationPortraitIcon_fullPath ?? (_FormationPortraitIcon_fullPath = "Res/05_Images/Texture/UIHeroRes/UIHeroFormationHalfBody/" + FormationPortraitIcon);

	public string FateTrajectoryImage_fullPath => _FateTrajectoryImage_fullPath ?? (_FateTrajectoryImage_fullPath = "Res/05_Images/Texture/UIHeroRes/UIHeroFateTrajectory/" + FateTrajectoryImage);

	public string LittleStoryHeadIcon_fullPath => _LittleStoryHeadIcon_fullPath ?? (_LittleStoryHeadIcon_fullPath = "Res/05_Images/Sprite/Icon_LittleStoryHeroHead/" + LittleStoryHeadIcon);

	public string BattleHalfBody_fullPath => _BattleHalfBody_fullPath ?? (_BattleHalfBody_fullPath = "Res/05_Images/Texture/UIHeroRes/UIHeroBattleHalfBody/" + BattleHalfBody);

	public string MiniL2D_fullPath => _MiniL2D_fullPath ?? (_MiniL2D_fullPath = "Res/03_Prefabs/MiniL2D/" + MiniL2D + ".prefab");

	public string UIHeroEvolutionPop_fullPath => _UIHeroEvolutionPop_fullPath ?? (_UIHeroEvolutionPop_fullPath = "Res/05_Images/Texture/" + UIHeroEvolutionPop);

	private CfgSkin(ByteBuf _buf, _TbCommonSkin _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		UnlockBasis = _buf.ReadInt();
		SoulId = _buf.ReadInt();
		HeroId = _buf.ReadInt();
		MaleSkin = _buf.ReadInt();
		IsHide = _buf.ReadBool();
		IsHideInSignBoardGirl = _buf.ReadBool();
		Type = (SkinType)_buf.ReadInt();
		Radius = _buf.ReadInt();
		EffectScale = _buf.ReadFloat();
		IsGeneral = _buf.ReadBool();
		ActiveDuration = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		RepeatCompensation = _commonData._field0.get_Item(index);
		Model = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		BattleModel = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		WidgetEntityAsset = _commonData._field2.get_Item(index3);
		DefaultSmallPet = _buf.ReadInt();
		SmallPetPoint = _buf.ReadInt();
		GainWay = TableCenter.GetI18NText(_buf.ReadInt());
		int index4 = _buf.ReadInt() - 1;
		HeadIcon = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		LittleStoryHeadIcon = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		FormationHeadIcon = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		FormationPortraitIcon = _commonData._field6.get_Item(index7);
		int index8 = _buf.ReadInt() - 1;
		FateTrajectoryImage = _commonData._field7.get_Item(index8);
		int index9 = _buf.ReadInt() - 1;
		PortraitIcon = _commonData._field8.get_Item(index9);
		int index10 = _buf.ReadInt() - 1;
		BattleStateHeadIcon = _commonData._field9.get_Item(index10);
		int index11 = _buf.ReadInt() - 1;
		BattleHalfBody = _commonData._field10.get_Item(index11);
		int index12 = _buf.ReadInt() - 1;
		UIHeroEvolutionPop = _commonData._field11.get_Item(index12);
		int index13 = _buf.ReadInt() - 1;
		CircleHeadIcon = _commonData._field12.get_Item(index13);
		int index14 = _buf.ReadInt() - 1;
		TeamBarHeadIcon = _commonData._field13.get_Item(index14);
		int index15 = _buf.ReadInt() - 1;
		PortraitStaticPrefab = _commonData._field14.get_Item(index15);
		int index16 = _buf.ReadInt() - 1;
		UIModel = _commonData._field15.get_Item(index16);
		int index17 = _buf.ReadInt() - 1;
		MiniL2D = _commonData._field16.get_Item(index17);
		UnlockCV = _buf.ReadInt();
		MallItemId = _buf.ReadInt();
		int index18 = _buf.ReadInt() - 1;
		Channels = _commonData._field17.get_Item(index18);
		int index19 = _buf.ReadInt() - 1;
		InvisibleChannels = _commonData._field18.get_Item(index19);
		NoticeId = _buf.ReadInt();
		int index20 = _buf.ReadInt() - 1;
		DressUnlockShow = _commonData._field19.get_Item(index20);
		StoryNpcId = _buf.ReadInt();
		Uni2DModelGirl = _buf.ReadInt();
		Uni2DModelKanban = _buf.ReadInt();
		int index21 = _buf.ReadInt() - 1;
		BornTL = _commonData._field20.get_Item(index21);
		int index22 = _buf.ReadInt() - 1;
		ActionBarHeadIcon = _commonData._field21.get_Item(index22);
		int index23 = _buf.ReadInt() - 1;
		ActionBarHeadPrefab = _commonData._field22.get_Item(index23);
		int index24 = _buf.ReadInt() - 1;
		InActionHeadIcon = _commonData._field23.get_Item(index24);
		BattleWinCV = _buf.ReadInt();
		BattleDefeatCV = _buf.ReadInt();
		int index25 = _buf.ReadInt() - 1;
		BattleBubbleGroup = _commonData._field24.get_Item(index25);
		int index26 = _buf.ReadInt() - 1;
		BattleBubbleHeroIn = _commonData._field25.get_Item(index26);
		int index27 = _buf.ReadInt() - 1;
		BattleBubbleSkill = _commonData._field26.get_Item(index27);
		int index28 = _buf.ReadInt() - 1;
		BattleBubbleHeroMove = _commonData._field27.get_Item(index28);
	}

	internal static CfgSkin DeserializeCfgSkin(ByteBuf _buf, _TbCommonSkin _commonData)
	{
		return new CfgSkin(_buf, _commonData);
	}
}
