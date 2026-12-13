using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePassOverviewItemIconUIController : UIControllerBase
{
	private BattlePassOverviewRewardItemUIController m_ownerCtrl;

	public CommonItemIconUIController m_itemCtrl;

	private const string m_rewardNormalStateMode = "Normal";

	private const string m_rewardGottenStateMode = "Gotten";

	private const string m_rewardCanGetStateMode = "CanGet";

	private const string m_rewardLockStateMode = "Lock";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_content;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./GetImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getImage;

	[AutoBind("./LockImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lockImage;

	[AutoBind("./Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_greyNumText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_content);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		m_itemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
		m_lockImage.transform.SetAsLastSibling();
		m_greyNumText.transform.SetAsLastSibling();
		m_getImage.transform.SetAsLastSibling();
	}

	public void Init()
	{
		m_itemCtrl.RegisterDefaultItemClick();
	}

	public void RegisterOwnerCtrl(BattlePassOverviewRewardItemUIController _1)
	{
		m_ownerCtrl = _1;
	}

	public void UpdateItem(int _1, ItemInfo _1, int _1, int _1, int _1, int _1, bool _1)
	{
		if (_1 == null)
		{
			m_stateCtrl.SetActiveSafely(_1: false);
			return;
		}
		m_stateCtrl.SetActiveSafely(_1: true);
		m_itemCtrl.SetItemInfo(_1);
		bool flag = _1 == 0;
		int num = ((!flag) ? _1 : _1);
		bool flag2 = ((!m_ownerCtrl.IsExtra) ? IsRewardCanGet(num, _1) : IsExtraRewardCanGet(num, _1, _1));
		bool flag3 = ((!m_ownerCtrl.IsExtra) ? IsRewardGot(num) : IsExtraRewardGot(num, _1, _1));
		bool flag4 = flag | _1;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (flag3)
		{
			text = "Gotten";
		}
		else if (flag4)
		{
			text = (flag2 ? "CanGet" : "Normal");
		}
		else
		{
			text = "Lock";
		}
		stateCtrl.SetToUIStateExtra(text);
		if (flag3 && !m_ownerCtrl.IsPreview)
		{
			m_itemCtrl.ShowGreyState();
			m_greyNumText.SetActiveSafely(_1: true);
			m_greyNumText.text = _1.Count.ToString();
		}
		else
		{
			m_itemCtrl.ShowNorState();
			m_greyNumText.SetActiveSafely(_1: false);
		}
	}

	private bool IsRewardCanGet(int _1, int _1)
	{
		if (_1 < m_ownerCtrl.Level)
		{
			return m_ownerCtrl.Level <= _1;
		}
		return false;
	}

	private bool IsExtraRewardCanGet(int _1, int _1, int _1)
	{
		if (_1 < _1)
		{
			return _1 > _1;
		}
		return false;
	}

	private bool IsRewardGot(int _1)
	{
		return _1 >= m_ownerCtrl.Level;
	}

	private bool IsExtraRewardGot(int _1, int _1, int _1)
	{
		if (_1 >= _1)
		{
			return _1 > _1;
		}
		return false;
	}
}
