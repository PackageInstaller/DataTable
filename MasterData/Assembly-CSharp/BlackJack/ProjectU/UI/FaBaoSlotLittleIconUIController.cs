using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSlotLittleIconUIController : UIControllerBase
{
	public int m_slotId;

	public FaBaoActor m_faBaoActor;

	public ConfigDataFaBaoSoulSlotInfo m_slotConf;

	protected FaBaoSoulSlotInfo m_slotInfo;

	protected FaBaoSoulType m_soulType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageIcon;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public bool IsUnlock
	{
		get
		{
			if (m_slotInfo != null)
			{
				return m_slotInfo.Unlock;
			}
			return false;
		}
	}

	public static FaBaoSlotLittleIconUIController CreateItemIcon(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_faBaoSoulSlotLittleIconPrefab), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<FaBaoSlotLittleIconUIController>(gameObject);
	}

	public void ShowItem(int p1, FaBaoActor p2)
	{
		m_slotId = p1;
		m_faBaoActor = p2;
		m_slotConf = ConfigDataLoader.Instance.GetConfigDataFaBaoSoulSlotInfo(p1);
		m_slotInfo = p2._0024UOC(p1, out m_soulType);
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void ShowInternal()
	{
		if (!IsUnlock)
		{
			int p = 0;
			bool flag = GameStaticVar.gamePlayer._0024jTD(m_faBaoActor, m_slotConf.GetPointLevelInfo(m_slotInfo.PointLevel + 1).PreCondInfoList, out p);
			m_panelState.SetToUIStateExtra(flag ? "Gray" : "Lock", p2: true);
			if (!string.IsNullOrEmpty(m_slotConf.SlotIcon))
			{
				m_imageIcon.sprite = AssetUtility.GetSprite(m_slotConf.SlotIcon);
			}
			m_text.text = "0/" + m_slotConf.PointExtInfos.Count;
			m_imageIcon.SetActiveSafely(p2: true);
		}
		else
		{
			m_text.text = m_slotInfo.PointLevel + "/" + m_slotConf.PointExtInfos.Count;
			m_panelState.SetToUIStateExtra("Normal");
			if (!string.IsNullOrEmpty(m_slotConf.SlotIcon))
			{
				m_imageIcon.sprite = AssetUtility.GetSprite(m_slotConf.SlotIcon);
			}
		}
	}
}
