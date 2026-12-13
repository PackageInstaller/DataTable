using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Spine.Unity;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MusicGameSpineActorUIController : UIControllerBase
{
	private GameObject m_spineLeft;

	private GameObject m_spineRight;

	[AutoBind("./Char", AutoBindAttribute.InitState.Active, false)]
	public GameObject m_spineRoot;

	[AutoBind("./Char/DummyLiang", AutoBindAttribute.InitState.Active, false)]
	public GameObject m_spineLeftRoot;

	[AutoBind("./Char/DummyYi", AutoBindAttribute.InitState.Active, false)]
	public GameObject m_spineRightRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_wushiNanSpine);
		m_spineLeft = GameObjectInstanteUtil.Instantiate(asset, m_spineLeftRoot.transform);
		asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_wushiNvSpine);
		m_spineRight = GameObjectInstanteUtil.Instantiate(asset, m_spineRightRoot.transform);
		Hide();
	}

	private float CalculateSpineTimeScale(int _1)
	{
		return 0.5f * (float)_1 / 60f;
	}

	public void Show(int _1)
	{
		StartCoroutine(DoShow(_1));
	}

	public IEnumerator DoShow(int _1)
	{
		yield return new WaitForSeconds(0.25f);
		float timeScale = CalculateSpineTimeScale(_1);
		m_spineLeft.gameObject.SetActive(value: true);
		SkeletonGraphic component = m_spineLeft.GetComponent<SkeletonGraphic>();
		if ((bool)component)
		{
			component.timeScale = timeScale;
			component.raycastTarget = false;
		}
		m_spineRight.gameObject.SetActive(value: true);
		SkeletonGraphic component2 = m_spineRight.GetComponent<SkeletonGraphic>();
		if ((bool)component2)
		{
			component2.timeScale = timeScale;
			component2.raycastTarget = false;
		}
	}

	public void Hide()
	{
		m_spineLeft.gameObject.SetActive(value: false);
		m_spineRight.gameObject.SetActive(value: false);
	}
}
