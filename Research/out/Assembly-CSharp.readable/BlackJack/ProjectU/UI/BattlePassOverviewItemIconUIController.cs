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

	public void RegisterOwnerCtrl(BattlePassOverviewRewardItemUIController p1)
	{
		m_ownerCtrl = p1;
	}

	public void UpdateItem(int p1, ItemInfo p2, int p3, int p4, int p5, int p6, bool p7)
	{
		if (p2 == null)
		{
			m_stateCtrl.SetActiveSafely(p2: false);
			return;
		}
		m_stateCtrl.SetActiveSafely(p2: true);
		m_itemCtrl.SetItemInfo(p2);
		bool flag = p1 == 0;
		int p8 = ((!flag) ? p3 : p4);
		bool flag2 = ((!m_ownerCtrl.IsExtra) ? IsRewardCanGet(p8, p5) : IsExtraRewardCanGet(p8, p5, p6));
		bool flag3 = ((!m_ownerCtrl.IsExtra) ? IsRewardGot(p8) : IsExtraRewardGot(p8, p5, p6));
		bool flag4 = flag | p7;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p9;
		if (flag3)
		{
			p9 = "Gotten";
		}
		else if (flag4)
		{
			p9 = (flag2 ? "CanGet" : "Normal");
		}
		else
		{
			p9 = "Lock";
		}
		stateCtrl.SetToUIStateExtra(p9);
		if (flag3 && !m_ownerCtrl.IsPreview)
		{
			m_itemCtrl.ShowGreyState();
			m_greyNumText.SetActiveSafely(p2: true);
			m_greyNumText.text = p2.Count.ToString();
		}
		else
		{
			m_itemCtrl.ShowNorState();
			m_greyNumText.SetActiveSafely(p2: false);
		}
	}

	private bool IsRewardCanGet(int p1, int p2)
	{
		if (p1 < m_ownerCtrl.Level)
		{
			return m_ownerCtrl.Level <= p2;
		}
		return false;
	}

	private bool IsExtraRewardCanGet(int p1, int p2, int p3)
	{
		if (p1 < p2)
		{
			return p2 > p3;
		}
		return false;
	}

	private bool IsRewardGot(int p1)
	{
		return p1 >= m_ownerCtrl.Level;
	}

	private bool IsExtraRewardGot(int p1, int p2, int p3)
	{
		if (p1 >= p2)
		{
			return p2 > p3;
		}
		return false;
	}
}
