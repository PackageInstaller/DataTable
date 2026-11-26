using Azur.Gameplay.Core.Asset;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class PetFavorUpUI
{
	private RectTransform m_root;

	private GameObject m_uiGo;

	private UIBinding m_uiBinding;

	private LTextMeshProUGUI m_favorUpText;

	public PetFavorUpUI(string uiPrefabPath, Transform root)
	{
		m_root = root as RectTransform;
		m_uiGo = PrefabManager.Instance.Instantiate(uiPrefabPath, EAssetOperationModule.UI, root);
		m_uiBinding = m_uiGo.transform.GetComponentInChildren<UIBinding>();
		m_favorUpText = m_uiBinding.GetBindComponent<LTextMeshProUGUI>("text_favorUp");
	}

	public void Dispose()
	{
		m_favorUpText = null;
		m_uiBinding = null;
		if (m_uiGo != null)
		{
			PrefabManager.Instance.Destroy(m_uiGo);
		}
		m_uiGo = null;
		m_root = null;
	}

	public void SetActive(bool isActive)
	{
		m_uiGo.SetActive(isActive);
	}

	public void SetPosition(Vector2 localPos)
	{
		if ((bool)m_uiGo && m_uiGo.transform is RectTransform rectTransform)
		{
			rectTransform.anchoredPosition = localPos;
		}
	}

	public void SetContent(uint favorUp)
	{
		m_favorUpText.text = $"+{favorUp}";
	}
}
