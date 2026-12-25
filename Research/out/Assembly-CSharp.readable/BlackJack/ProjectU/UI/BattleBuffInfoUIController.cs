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

	public void SetBuffInfo(Buf p1)
	{
		m_buffInfo = p1;
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1.BufId);
		if (configDataActorBufInfo != null)
		{
			string arg = ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey);
			string arg2 = ConfigDataUtils._0024Shb(configDataActorBufInfo.BuffDescStrKey);
			if (p1.StoreValue.m_isStoreValue)
			{
				arg2 = string.Format(ConfigDataUtils._0024Shb(configDataActorBufInfo.BuffDynamicDescStrKey), string.Empty, p1.StoreValue.m_storeValue1, p1.StoreValue.m_storeValue2, p1.StoreValue.m_storeValue3, p1.StoreValue.m_storeValue4, p1.StoreValue.m_storeValue5);
			}
			m_descText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BuffDescFormat), arg, arg2);
			if (BattleUtility.IsBuffLifeTimeInfinite(configDataActorBufInfo.LifeTime))
			{
				m_leftTimeText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PermanentBuffDescription);
			}
			else
			{
				string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnLeftDescFormat);
				m_leftTimeText.text = string.Format(format, p1.LifeTime);
			}
			m_buffIcon.sprite = (string.IsNullOrEmpty(configDataActorBufInfo.Icon) ? null : ResourceManager.Instance.LoadAssetSync<Sprite>(configDataActorBufInfo.Icon));
			string p2 = "Green";
			if (configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Good)
			{
				p2 = "Blue";
			}
			else if (configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Bad)
			{
				p2 = "Red";
			}
			else if (configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Other || configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Special)
			{
				p2 = "Other";
			}
			m_buffBg.SetToUIStateExtra(p2);
			if (m_buffLine != null)
			{
				m_buffLine.SetToUIStateExtra(p2);
			}
			m_buffNum.text = ((p1.Level <= 1) ? "" : p1.Level.ToString());
			gameObject.SetActiveSafely(p2: true);
			bool flag = configDataActorBufInfo.OtherBuffFlag || (!configDataActorBufInfo.OtherBuffFlag && configDataActorBufInfo.CanBeDispersed && (configDataActorBufInfo.Categories.ContainsForBufCategory(BufCategory.BufCategory_Enhance) || configDataActorBufInfo.Categories.ContainsForBufCategory(BufCategory.BufCategory_Weak)));
			m_buffLine.SetActiveSafely(!flag);
		}
	}
}
