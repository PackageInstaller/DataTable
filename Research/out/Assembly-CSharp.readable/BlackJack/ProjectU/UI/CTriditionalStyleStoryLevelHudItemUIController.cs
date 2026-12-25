using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStoryLevelHudItemUIController : UIControllerBase
{
	protected Camera m_sceneCamera;

	private GameObject m_hudRoot;

	private int m_mapPointId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./WayPointItem/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameText;

	public void UpdateItem(int p1, GameObject p2, Camera p3)
	{
		m_sceneCamera = p3;
		m_hudRoot = p2;
		m_mapPointId = p1;
		ConfigDataUnrealSeaCTriditionalStyleMapPointInfo configDataUnrealSeaCTriditionalStyleMapPointInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleMapPointInfo(p1);
		if (configDataUnrealSeaCTriditionalStyleMapPointInfo != null)
		{
			m_nameText.SetTextSafely(configDataUnrealSeaCTriditionalStyleMapPointInfo.MapPointName);
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra("Show", p2: true, p3: false);
			}
		}
	}

	public virtual void ShowOrHideItem(int p1)
	{
		ConfigDataUnrealSeaCTriditionalStyleMapPointInfo configDataUnrealSeaCTriditionalStyleMapPointInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleMapPointInfo(m_mapPointId);
		if (configDataUnrealSeaCTriditionalStyleMapPointInfo != null && !(m_stateCtrl == null))
		{
			if (configDataUnrealSeaCTriditionalStyleMapPointInfo.GroupName == string.Empty)
			{
				m_stateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra((p1 == m_mapPointId) ? "Show" : "Hide", p2: false, p3: false);
			}
		}
	}

	private void LateUpdate()
	{
		AdjustPos();
	}

	protected virtual void AdjustPos()
	{
		if (m_sceneCamera != null && m_hudRoot != null)
		{
			CTriditionalStyleStoryUIUtil.AdjustUIPosByHud(m_sceneCamera, gameObject, m_hudRoot.transform.position);
		}
	}
}
