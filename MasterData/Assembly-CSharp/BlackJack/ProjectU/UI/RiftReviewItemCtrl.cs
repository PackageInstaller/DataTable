using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftReviewItemCtrl : UIControllerBase
{
	public Action<RiftReviewItemCtrl> EventOnChapterItemClick;

	private ConfigDataRiftReviewSectionInfo m_sectionConf;

	private int m_index;

	private bool m_isUnLock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./DarkText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_darkText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipsText;

	[AutoBind("./TagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tagGroup;

	[AutoBind("./TagGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valText;

	[AutoBind("./TagGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagImage;

	[AutoBind("./ClearText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_clearText;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_redMark;

	public bool IsUnLock => m_isUnLock;

	public int IndexCtrl => m_index;

	public ConfigDataRiftReviewSectionInfo ChapterConfInfo => m_sectionConf;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		gameObject.GetOrAddComponent<UDragEnhanceView>();
		SetButtonClickListener("m_itemButton", OnChapterItemClick);
	}

	public void Initialize(ConfigDataRiftReviewSectionInfo _1, int _1)
	{
		m_sectionConf = _1;
		m_index = _1;
		int _2 = 0;
		m_isUnLock = GameStaticVar.gamePlayer._0024wWD(_1.ID, out _2);
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		m_darkText.text = ConfigDataUtils._0024kGb(m_sectionConf.NameStrKey);
		m_text.text = ConfigDataUtils._0024kGb(m_sectionConf.NameStrKey);
		m_uiStateController.SetToUIStateExtra(m_isUnLock ? "Normal" : "Lock");
		RepeatedField<RiftShowReward> maxReward = m_sectionConf.MaxReward;
		m_tagGroup.SetActiveSafely(_1: false);
		if (maxReward != null && maxReward.Count > 0)
		{
			m_tagGroup.SetActiveSafely(m_isUnLock);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(maxReward.get_Item(0).ItemId);
			m_tagImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			ItemInfo  = null;
			GameStaticVar.gamePlayer._0024kvd(m_sectionConf.ID, out , out var _2, out var _3);
			m_valText.text = _2 + "/" + _3;
		}
		bool flag = GameStaticVar.gamePlayer._0024WWD(m_sectionConf.ID);
		m_clearText.SetActiveSafely(flag);
		TimeSpan leftOpenTime = RiftReviewUtils.GetLeftOpenTime(ChapterConfInfo);
		if (!leftOpenTime.Equals(TimeSpan.Zero))
		{
			if (leftOpenTime.Days > 0)
			{
				_ = leftOpenTime.Days;
			}
			string arg = UIUtility.TimeSpanToString(leftOpenTime);
			arg = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MoziUnlockTimeInfo), arg);
			m_tipsText.text = arg;
		}
		else
		{
			m_tipsText.text = StringTableId.StringTableId_OldRegionTip1.GetString();
		}
		m_redMark.SetActiveSafely(_1: false);
		if (m_isUnLock && !flag && !RiftReviewUtils.IsRiftLevelInRecord(m_sectionConf.ID))
		{
			m_redMark.SetActiveSafely(_1: true);
		}
	}

	private void OnChapterItemClick(UIControllerBase _1)
	{
		if (EventOnChapterItemClick != null)
		{
			EventOnChapterItemClick(this);
		}
	}

	public void SetSelectState(bool _1)
	{
		UpdateInfo();
	}
}
