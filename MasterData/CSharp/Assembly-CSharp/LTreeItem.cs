using DG.Tweening;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

public class LTreeItem : MonoBehaviour
{
	public LTree parent;

	private Tween m_tween;

	public int index;

	public bool open;

	public RectTransform contentTransform;

	private int m_nHeight;

	private void Start()
	{
		LTree componentInParent = GetComponentInParent<LTree>(includeInactive: true);
		if (!(componentInParent == null))
		{
			parent = componentInParent;
			componentInParent.AddItem(this);
			index = componentInParent.listTreeItems.Count - 1;
			GetComponentInChildren<LButton>().onClick.AddListener(onClick);
			int nHeight = (int)contentTransform.sizeDelta.y;
			m_nHeight = nHeight;
			float x = GetComponentInChildren<LScrollView>().GetComponent<RectTransform>().sizeDelta.x;
			if (!open)
			{
				GetComponentInChildren<LScrollView>().GetComponent<RectTransform>().GetComponent<RectTransform>().sizeDelta = new Vector2(x, 0f);
			}
			else
			{
				GetComponentInChildren<LScrollView>().GetComponent<RectTransform>().GetComponent<RectTransform>().sizeDelta = new Vector2(x, m_nHeight);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
		}
	}

	private void onClick()
	{
		if (!(parent == null))
		{
			parent.SwitchTreeItem(index);
		}
	}

	private void Update()
	{
		int num = (int)contentTransform.sizeDelta.y;
		if (num != m_nHeight)
		{
			m_nHeight = num;
			float x = GetComponentInChildren<LScrollView>().GetComponent<RectTransform>().sizeDelta.x;
			if (!open)
			{
				GetComponentInChildren<LScrollView>().GetComponent<RectTransform>().GetComponent<RectTransform>().sizeDelta = new Vector2(x, 0f);
			}
			else
			{
				GetComponentInChildren<LScrollView>().GetComponent<RectTransform>().GetComponent<RectTransform>().sizeDelta = new Vector2(x, m_nHeight);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
		}
	}

	private void OnDestroy()
	{
		m_tween?.Kill();
	}

	public void OpenWithAnimation()
	{
		open = true;
		float x = GetComponentInChildren<LScrollView>().GetComponent<RectTransform>().sizeDelta.x;
		_ = GetComponentInChildren<LScrollView>().GetComponent<RectTransform>().sizeDelta;
		RectTransform component = GetComponentInChildren<LScrollView>().GetComponent<RectTransform>();
		m_tween = component.DOSizeDelta(new Vector2(x, m_nHeight), 0.3f);
		open = true;
		LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
	}

	public void CloseWithAnimation()
	{
		open = false;
		float x = GetComponentInChildren<LScrollView>().GetComponent<RectTransform>().sizeDelta.x;
		RectTransform component = GetComponentInChildren<LScrollView>().GetComponent<RectTransform>();
		m_tween = component.DOSizeDelta(new Vector2(x, 0f), 0.3f);
		open = false;
		LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
	}
}
