using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleBuffInfoUIController : UIControllerBase
{
	private Buf m_buffInfo;

	[AutoBind("./TimeRound/Category/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_leftTimeText;

	[AutoBind("./Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_descText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameText;

	[AutoBind("./BuffIcon/BuffIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_buffIcon;

	[AutoBind("./BuffIcon/BuffBG", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_buffBg;

	[AutoBind("./BuffIcon/BuffNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_buffNum;

	[AutoBind("./BuffIcon/BuffLine", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_buffLine;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetBuffInfo(Buf _1)
	{
		m_buffInfo = _1;
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1.BufId);
		if (configDataActorBufInfo != null)
		{
			string arg = ConfigDataUtils._0024kGb(configDataActorBufInfo.NameDescStrKey);
			string arg2 = ConfigDataUtils._0024kGb(configDataActorBufInfo.BuffDescStrKey);
			if (_1.StoreValue.m_isStoreValue)
			{
				arg2 = string.Format(ConfigDataUtils._0024kGb(configDataActorBufInfo.BuffDynamicDescStrKey), string.Empty, _1.StoreValue.m_storeValue1, _1.StoreValue.m_storeValue2, _1.StoreValue.m_storeValue3, _1.StoreValue.m_storeValue4, _1.StoreValue.m_storeValue5);
			}
			m_descText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_BuffDescFormat), arg, arg2);
			if (BattleUtility.IsBuffLifeTimeInfinite(configDataActorBufInfo.LifeTime))
			{
				m_leftTimeText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_PermanentBuffDescription);
			}
			else
			{
				string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnLeftDescFormat);
				m_leftTimeText.text = string.Format(format, _1.LifeTime);
			}
			m_buffIcon.sprite = (string.IsNullOrEmpty(configDataActorBufInfo.Icon) ? null : ResourceManager.Instance.LoadAssetSync<Sprite>(configDataActorBufInfo.Icon));
			string text = "Green";
			if (configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Good)
			{
				text = "Blue";
			}
			else if (configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Bad)
			{
				text = "Red";
			}
			else if (configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Other || configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Special)
			{
				text = "Other";
			}
			m_buffBg.SetToUIStateExtra(text);
			if (m_buffLine != null)
			{
				m_buffLine.SetToUIStateExtra(text);
			}
			m_buffNum.text = ((_1.Level <= 1) ? "" : _1.Level.ToString());
			gameObject.SetActiveSafely(_1: true);
			bool flag = configDataActorBufInfo.OtherBuffFlag || (!configDataActorBufInfo.OtherBuffFlag && configDataActorBufInfo.CanBeDispersed && (configDataActorBufInfo.Categories.ContainsForBufCategory(BufCategory.BufCategory_Enhance) || configDataActorBufInfo.Categories.ContainsForBufCategory(BufCategory.BufCategory_Weak)));
			m_buffLine.SetActiveSafely(!flag);
		}
	}
}
