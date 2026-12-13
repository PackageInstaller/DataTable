using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ChestBox3DController : UIControllerBase
{
	private Animator m_animator;

	private GameObject m_boxObj;

	[AutoBind("./Camera", AutoBindAttribute.InitState.NotInit, false)]
	protected Camera m_camera;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		AddTreaxBox();
	}

	public void UpdateView()
	{
		StarPlayAnimation();
	}

	public void StarPlayAnimation()
	{
		if ((bool)m_animator)
		{
			m_animator.SetTrigger("Start");
		}
	}

	public void AddTreaxBox()
	{
		m_boxObj = AssetUtility.GetAsset<GameObject>("");
		if ((bool)m_boxObj)
		{
			m_animator = m_boxObj.GetComponent<Animator>();
			m_boxObj.SetParent(m_actorDummy.gameObject);
			m_boxObj.transform.localPosition = Vector3.zero;
		}
	}
}
