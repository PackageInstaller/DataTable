using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgQuest
{
	private string _ChapterIcon_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Description { get; private set; }

	public string ChapterName { get; private set; }

	public string ChapterIcon { get; private set; }

	public QuestType Type { get; private set; }

	public int SubType { get; private set; }

	public IReadOnlyList<int> TypeParam { get; private set; }

	public int SortOrder { get; private set; }

	public bool IsHide { get; private set; }

	public int AcceptMode { get; private set; }

	public int ManualCondition { get; private set; }

	public int FunctionOpen { get; private set; }

	public int PreQuest { get; private set; }

	public bool IsInherit { get; private set; }

	public bool IsRepeat { get; private set; }

	public int ReceiveStory { get; private set; }

	public bool IsTraceable { get; private set; }

	public bool IsAutoTrace { get; private set; }

	public int TargetRegion { get; private set; }

	public IReadOnlyList<int> TargetShowEntity { get; private set; }

	public IReadOnlyList<int> TargetRangeSize { get; private set; }

	public int BackupTargetRegion { get; private set; }

	public IReadOnlyList<int> BackupTargetShowEntity { get; private set; }

	public IReadOnlyList<int> BackupTargetRangeSize { get; private set; }

	public bool CanFail { get; private set; }

	public IReadOnlyList<int> FaildReTryEntity { get; private set; }

	public IReadOnlyList<int> ReTryCleanItem { get; private set; }

	public int Source { get; private set; }

	public IReadOnlyList<int> AcceptGiveItem { get; private set; }

	public IReadOnlyList<int> CommitCostItem { get; private set; }

	public IReadOnlyList<int> CornerMarkItem { get; private set; }

	public IReadOnlyList<int> CommitDeleteItem { get; private set; }

	public QuestCommitType CommitType { get; private set; }

	public int CommitStory { get; private set; }

	public bool CommitedIsShow { get; private set; }

	public IReadOnlyList<int> CommitExecution { get; private set; }

	public int RewardShowType { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public IReadOnlyList<int> HideReward { get; private set; }

	public int GetPaypoint { get; private set; }

	public string TargetDescription { get; private set; }

	public QuestTargetType TargetType { get; private set; }

	public IReadOnlyList<int> TargetParams { get; private set; }

	public int TargetNum { get; private set; }

	public IReadOnlyList<int> ChildQuests { get; private set; }

	public int AutoAcceptCondId { get; private set; }

	public int InitNum { get; private set; }

	public int MaxPhase { get; private set; }

	public int GameArea { get; private set; }

	public int ForceMainCityTime { get; private set; }

	public IReadOnlyList<int> PrivateEntityLayer { get; private set; }

	public IReadOnlyList<int> EntityLayerPriority { get; private set; }

	public string ChapterIcon_fullPath => _ChapterIcon_fullPath ?? (_ChapterIcon_fullPath = "Res/05_Images/Texture/QuestChapter/" + ChapterIcon + ".png");

	private CfgQuest(ByteBuf _buf, _TbCommonQuest _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Description = TableCenter.GetI18NText(_buf.ReadInt());
		ChapterName = TableCenter.GetI18NText(_buf.ReadInt());
		int index = _buf.ReadInt() - 1;
		ChapterIcon = _commonData._field0.get_Item(index);
		Type = (QuestType)_buf.ReadInt();
		SubType = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		TypeParam = _commonData._field1.get_Item(index2);
		SortOrder = _buf.ReadInt();
		IsHide = _buf.ReadBool();
		AcceptMode = _buf.ReadInt();
		ManualCondition = _buf.ReadInt();
		FunctionOpen = _buf.ReadInt();
		PreQuest = _buf.ReadInt();
		IsInherit = _buf.ReadBool();
		IsRepeat = _buf.ReadBool();
		ReceiveStory = _buf.ReadInt();
		IsTraceable = _buf.ReadBool();
		IsAutoTrace = _buf.ReadBool();
		TargetRegion = _buf.ReadInt();
		int index3 = _buf.ReadInt() - 1;
		TargetShowEntity = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		TargetRangeSize = _commonData._field3.get_Item(index4);
		BackupTargetRegion = _buf.ReadInt();
		int index5 = _buf.ReadInt() - 1;
		BackupTargetShowEntity = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		BackupTargetRangeSize = _commonData._field5.get_Item(index6);
		CanFail = _buf.ReadBool();
		int index7 = _buf.ReadInt() - 1;
		FaildReTryEntity = _commonData._field6.get_Item(index7);
		int index8 = _buf.ReadInt() - 1;
		ReTryCleanItem = _commonData._field7.get_Item(index8);
		Source = _buf.ReadInt();
		int index9 = _buf.ReadInt() - 1;
		AcceptGiveItem = _commonData._field8.get_Item(index9);
		int index10 = _buf.ReadInt() - 1;
		CommitCostItem = _commonData._field9.get_Item(index10);
		int index11 = _buf.ReadInt() - 1;
		CornerMarkItem = _commonData._field10.get_Item(index11);
		int index12 = _buf.ReadInt() - 1;
		CommitDeleteItem = _commonData._field11.get_Item(index12);
		CommitType = (QuestCommitType)_buf.ReadInt();
		CommitStory = _buf.ReadInt();
		CommitedIsShow = _buf.ReadBool();
		int index13 = _buf.ReadInt() - 1;
		CommitExecution = _commonData._field12.get_Item(index13);
		RewardShowType = _buf.ReadInt();
		int index14 = _buf.ReadInt() - 1;
		Reward = _commonData._field13.get_Item(index14);
		int index15 = _buf.ReadInt() - 1;
		HideReward = _commonData._field14.get_Item(index15);
		GetPaypoint = _buf.ReadInt();
		TargetDescription = TableCenter.GetI18NText(_buf.ReadInt());
		TargetType = (QuestTargetType)_buf.ReadInt();
		int index16 = _buf.ReadInt() - 1;
		TargetParams = _commonData._field15.get_Item(index16);
		TargetNum = _buf.ReadInt();
		int index17 = _buf.ReadInt() - 1;
		ChildQuests = _commonData._field16.get_Item(index17);
		AutoAcceptCondId = _buf.ReadInt();
		InitNum = _buf.ReadInt();
		MaxPhase = _buf.ReadInt();
		GameArea = _buf.ReadInt();
		ForceMainCityTime = _buf.ReadInt();
		int index18 = _buf.ReadInt() - 1;
		PrivateEntityLayer = _commonData._field17.get_Item(index18);
		int index19 = _buf.ReadInt() - 1;
		EntityLayerPriority = _commonData._field18.get_Item(index19);
	}

	internal static CfgQuest DeserializeCfgQuest(ByteBuf _buf, _TbCommonQuest _commonData)
	{
		return new CfgQuest(_buf, _commonData);
	}
}
