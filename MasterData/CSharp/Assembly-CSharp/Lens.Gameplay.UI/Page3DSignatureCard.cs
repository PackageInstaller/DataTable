using Azur.Gameplay;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("page3DSignatureCard")]
public class Page3DSignatureCard : Page
{
	private const string BUTON_CLOSE = "buton_close";

	private LButtonBinderWrap<UnityAction> m_butonClose;

	private const string IMG_RT = "img_RT";

	private LRawImage m_imgRt;

	private LoadComponent m_loader;

	private Material m_rawImageMat;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgRt = bind.GetComponent<LRawImage>("img_RT");
		m_butonClose = new LButtonBinderWrap<UnityAction>("buton_close", bind);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_loader = AddComponent<LoadComponent>();
		m_loader.Load("Program/UIScene/3DSignatureCard/3DCardScene.prefab", LuaUtility.GetRootNode()).transform.position = UIManager.SceneLoadDefaultPosition;
		m_rawImageMat = AssetManager.Instance.Instantiate(m_imgRt.material.name, m_imgRt.material);
		m_rawImageMat.EnableKeyword("FIX_TO_GAMMA");
		m_imgRt.material = m_rawImageMat;
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void OnClickClose()
	{
		UIManager.Close("page3DSignatureCard");
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
		if (m_rawImageMat != null)
		{
			AssetManager.Instance.DestroyInstantiatedObj(m_rawImageMat);
			m_rawImageMat = null;
		}
	}

	public override void Created()
	{
		m_butonClose.Add = OnClickClose;
	}
}
