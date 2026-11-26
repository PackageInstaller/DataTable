using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMultiMainEnter : UIModule
{
	private LButton m_Click;

	private GameObject m_Root;

	private Animation m_Anim;

	public override void Created()
	{
		InitStaticUI();
		m_Click?.onClick.AddListener(OnClick);
		m_Click?.onPointerEnter.AddListener(OnPointerEnter);
		m_Click?.onPointerExit.AddListener(OnPointerExit);
	}

	public override void Destroy()
	{
		m_Click?.onClick.RemoveListener(OnClick);
		m_Click?.onPointerEnter.RemoveListener(OnPointerEnter);
		m_Click?.onPointerExit.RemoveListener(OnPointerExit);
		base.Destroy();
		ClearStaticUI();
	}

	private void InitStaticUI()
	{
		m_Click = bind.GetComponent<LButton>("Button");
		m_Root = bind.GetComponent<RectTransform>("go")?.gameObject;
		m_Anim = bind.GetComponent<Animation>("anim");
		if (m_Root == null)
		{
			MJLog.LogError("ModuleMultiMainEnter: go not found");
		}
		if (m_Click == null)
		{
			MJLog.LogError("ModuleMultiMainEnter: Button not found");
		}
		if (m_Anim == null)
		{
			MJLog.LogError("ModuleMultiMainEnter: Animation not found");
		}
	}

	private void ClearStaticUI()
	{
		m_Click = null;
	}

	private void OnClick()
	{
		m_Anim.Play("anim_modulemultimainenter_click");
		UIManager.Open<PageMultiTeam>();
	}

	private void OnPointerEnter()
	{
		m_Anim.Play("anim_modulemultimainenter_suspend");
	}

	private void OnPointerExit()
	{
		m_Anim.Play("anim_modulemultimainenter_leave");
	}
}
