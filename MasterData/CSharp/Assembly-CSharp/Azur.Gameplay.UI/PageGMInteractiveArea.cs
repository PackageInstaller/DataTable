using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pageGMInteractiveArea")]
public class PageGMInteractiveArea : Page
{
	protected const string INTERACTIVE_AREA = "interactiveArea";

	protected RectTransform m_interactiveArea;

	private Color m_baseColor = new Color(1f, 0f, 0f, 0.35f);

	private float m_darkenStep = 0.12f;

	private float m_maxDarken = 0.8f;

	private List<RectTransform> m_transformPool = new List<RectTransform>();

	private int m_index;

	private bool m_isFreedom;

	private CancellationTokenSource m_cts;

	public override void BindComponent()
	{
		base.BindComponent();
		m_interactiveArea = bind.GetComponent<RectTransform>("interactiveArea");
	}

	public override void Created()
	{
		m_transformPool.Add(m_interactiveArea);
		m_index = 0;
		UIManager.RegisterEvent(EUIStatus.Showed, _OnPageOpen);
	}

	public override void OnClose()
	{
		UIManager.UnregisterEvent(EUIStatus.Showed, _OnPageOpen);
		for (int i = 1; i < m_transformPool.Count; i++)
		{
			UnityEngine.Object.Destroy(m_transformPool.get_Item(i).gameObject);
		}
		m_cts?.Cancel();
		m_cts?.Dispose();
	}

	public override void OnPreOpen()
	{
		_RefreshInteractiveArea();
	}

	public override void OnTopChange()
	{
		m_index = 0;
		_RefreshInteractiveAreaDelay().Forget();
	}

	private async UniTask _RefreshInteractiveAreaDelay()
	{
		try
		{
			m_cts?.Cancel();
			m_cts?.Dispose();
			m_cts = new CancellationTokenSource();
			await UniTask.DelayFrame(30, PlayerLoopTiming.Update, m_cts.Token);
			_RefreshInteractiveArea();
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void _RefreshInteractiveArea()
	{
		Page page = null;
		if (m_isFreedom)
		{
			List<Page> allPages = UIManager.GetAllPages(EUIGroup.Freedom);
			for (int i = 0; i < allPages.Count; i++)
			{
				if (allPages.get_Item(i) != this)
				{
					page = allPages.get_Item(i);
					break;
				}
			}
			if (page != null)
			{
				_ParseInteractiveArea(page);
				return;
			}
			m_isFreedom = false;
		}
		page = UIManager.GetTopPage(EUIGroup.Stack);
		_ParseInteractiveArea(page);
	}

	private void _ParseInteractiveArea(Page page)
	{
		if (page == null)
		{
			UIManager.Close(name);
			return;
		}
		_TraverseChildren(page.gameObject.transform, 0);
		_HideNotUsingArea();
	}

	private void _TraverseChildren(Transform tran, int depth)
	{
		if (tran.gameObject.activeSelf)
		{
			if (tran.TryGetComponent<LButton>(out var _))
			{
				_SetSingleInteractiveArea(tran, depth++);
			}
			for (int i = 0; i < tran.childCount; i++)
			{
				Transform child = tran.GetChild(i);
				_TraverseChildren(child, depth);
			}
		}
	}

	private void _SetSingleInteractiveArea(Transform tran, int depth)
	{
		RectTransform rectTransform = tran as RectTransform;
		if (!(rectTransform == null))
		{
			RectTransform rectTransform2 = _GetInteractiveAreaTran();
			rectTransform2.SetSiblingIndex(depth);
			rectTransform2.gameObject.name = tran.gameObject.name;
			Vector3[] array = new Vector3[4];
			rectTransform.GetWorldCorners(array);
			Vector3 vector = gameObject.transform.InverseTransformPoint(array[0]);
			Vector3 vector2 = gameObject.transform.InverseTransformPoint(array[2]);
			float x = vector2.x - vector.x;
			float y = vector2.y - vector.y;
			Vector2 anchorMin = (rectTransform2.anchorMax = new Vector2(0.5f, 0.5f));
			rectTransform2.anchorMin = anchorMin;
			rectTransform2.pivot = new Vector2(0.5f, 0.5f);
			Vector3 localPosition = (vector + vector2) * 0.5f;
			rectTransform2.sizeDelta = new Vector2(x, y);
			rectTransform2.localPosition = localPosition;
			rectTransform2.localRotation = Quaternion.identity;
			rectTransform2.localScale = tran.localScale;
			if (rectTransform2.TryGetComponent<LImage>(out var component))
			{
				component.color = _GetColorByDepth(depth);
			}
		}
	}

	private Color _GetColorByDepth(int depth)
	{
		int num = 6;
		int num2 = depth % num;
		int num3 = depth / num;
		float h = (float)num2 / (float)num;
		float s = 0.75f;
		float v = Mathf.Clamp01(1f - (float)num3 * 0.15f);
		Color result = Color.HSVToRGB(h, s, v);
		result.a = 0.35f;
		return result;
	}

	private RectTransform _GetInteractiveAreaTran()
	{
		if (m_index < m_transformPool.Count)
		{
			RectTransform rectTransform = m_transformPool.get_Item(m_index++);
			rectTransform.gameObject.SetActive(value: true);
			return rectTransform;
		}
		RectTransform component = UnityEngine.Object.Instantiate(m_interactiveArea.gameObject, gameObject.transform).GetComponent<RectTransform>();
		m_transformPool.Add(component);
		m_index++;
		return component;
	}

	private void _HideNotUsingArea()
	{
		for (int i = m_index; i < m_transformPool.Count; i++)
		{
			m_transformPool.get_Item(i).gameObject.SetActive(value: false);
		}
	}

	private void _OnPageOpen(EUIStatus eType, VarList args)
	{
		string text = args.GetString(0);
		if (!(text == name))
		{
			switch (text)
			{
			case "pageNetworkWaiting":
				return;
			case "pageCommonCutIn":
				return;
			case "pageShortcutGuidePc":
				return;
			}
			m_index = 0;
			m_isFreedom = UIManager.GetPageConfig(text).group == EUIGroup.Freedom;
			_RefreshInteractiveAreaDelay().Forget();
		}
	}
}
