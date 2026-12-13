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

	public void UpdateItem(int _1, GameObject _1, Camera _1)
	{
		m_sceneCamera = _1;
		m_hudRoot = _1;
		m_mapPointId = _1;
		ConfigDataUnrealSeaCTriditionalStyleMapPointInfo configDataUnrealSeaCTriditionalStyleMapPointInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleMapPointInfo(_1);
		if (configDataUnrealSeaCTriditionalStyleMapPointInfo != null)
		{
			m_nameText.SetTextSafely(configDataUnrealSeaCTriditionalStyleMapPointInfo.MapPointName);
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra("Show", true, false);
			}
		}
	}

	public virtual void ShowOrHideItem(int _1)
	{
		ConfigDataUnrealSeaCTriditionalStyleMapPointInfo configDataUnrealSeaCTriditionalStyleMapPointInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleMapPointInfo(m_mapPointId);
		if (configDataUnrealSeaCTriditionalStyleMapPointInfo != null && !(m_stateCtrl == null))
		{
			if (configDataUnrealSeaCTriditionalStyleMapPointInfo.GroupName == string.Empty)
			{
				m_stateCtrl.SetToUIStateExtra("Show", false, false);
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra((_1 == m_mapPointId) ? "Show" : "Hide", false, false);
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
