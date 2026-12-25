using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MultiplexLinearActivityUICtrl : UIControllerBase
{
	public MultiplexLinearActivityUITask mUITask;

	private PlayerCurrencyUIController mCurrencyCtrl;

	private UnRealSeaStarBonusUICtrl mBonusCtrl;

	private MLActivityLevelDesUICtrl mLvDesCtrl;

	private MLActivityLevelDlgUICtrl mLvDlgCtrl;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCurrency;

	[AutoBind("./UnderGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goUnderGrp;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./ChapterPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goLvDes;

	[AutoBind("./EntryPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDlgEntry;

	[AutoBind("./ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnShop;

	[AutoBind("./VideoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnVideo;

	[AutoBind("./TimeGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtActivityTime;

	[AutoBind("./TimeGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtActivityStoreTime;

	[AutoBind("./TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goTime;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		mCurrencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_goCurrency);
		mCurrencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		mBonusCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaStarBonusUICtrl>(m_goUnderGrp);
		mLvDesCtrl = GameObjectUtility.AddControllerToGameObject<MLActivityLevelDesUICtrl>(m_goLvDes);
		mLvDlgCtrl = GameObjectUtility.AddControllerToGameObject<MLActivityLevelDlgUICtrl>(m_goDlgEntry);
		mLvDlgCtrl.m_MainCtrl = this;
		m_btnVideo.AddClickListener(OnPlayVideo);
		m_btnShop.AddClickListener(OnShop);
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	public void OnPlayVideo()
	{
		mUITask.MapTask.PlayVideo();
	}

	public void OnShop()
	{
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(mUITask.MapTask.mSetting.ActivityID);
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("MultiplexLinearActivityUICtrl storeId is null !");
			return;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			int? num = recycleStoreInstanceId;
			Debug.LogError("ActivityStoreExchangeUITask storeInfo is null !!!" + num);
		}
		else
		{
			ActivityStoreExchangeUITask.StartTask(exchangeStore, mUITask.CurrentIntent);
		}
	}

	public void Show(ConfigDataUnrealSeaInfo p1)
	{
		if (p1.DialogSectionId > 0)
		{
			mLvDlgCtrl.Show(p1, mUITask.MapTask.mSetting);
		}
		else
		{
			mLvDesCtrl.Show(p1, mUITask.MapTask.mSetting);
		}
	}

	public void Show()
	{
		gameObject.SetActiveSafely(p2: true);
		mLvDesCtrl.SetActiveSafely(p2: false);
		mLvDlgCtrl.SetActiveSafely(p2: false);
		mBonusCtrl.Show(mUITask.MapTask.mSetting);
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(mUITask.MapTask.mSetting.ActivityID);
		if (activityInfo != null)
		{
			m_goTime.SetActiveSafely(p2: true);
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
			m_txtActivityTime.text = activityInfo._0024Gke().ToString(text) + "-" + activityInfo._0024hke().ToString(text);
			m_txtActivityStoreTime.text = activityInfo._0024Gke().ToString(text) + "-" + activityInfo._0024Hke().ToString(text);
		}
		else
		{
			m_goTime.SetActiveSafely(p2: false);
		}
	}

	public void Initial()
	{
		m_btnVideo.SetActiveSafely(mUITask.MapTask.CanPlayVideo());
	}
}
