using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MusicGameFireworksUIController : UIControllerBase
{
	private IEnumerator m_doFireworksII;

	private List<float> m_fireworksIIAlphas = new List<float>(8);

	[AutoBind("./Fireworks", AutoBindAttribute.InitState.Active, false)]
	public RectTransform m_fireworksIRoot;

	[AutoBind("./Fireworks2", AutoBindAttribute.InitState.Active, false)]
	public RectTransform m_fireworksIIRoot;

	[AutoBind("./Detail2/FireWorkFx1", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_floorFireworksIRoot;

	[AutoBind("./Detail2/FireWorkFx2", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_floorFireworksIIRoot;

	[Header("烟花I：间隔时间")]
	[Range(0.01f, 5f)]
	public float m_fireworksInterval = 1.7f;

	[Header("烟花I：选择界面烟花节点（索引>=0）")]
	public int[] m_fireworksForSelectionPanel = new int[5] { 0, 1, 2, 4, 5 };

	[Header("烟花I：游戏界面烟花节点（索引>=0）")]
	public int[] m_fireworksForGamePanel = new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 };

	[Header("烟花II：间隔时间")]
	[Range(0.01f, 5f)]
	public float m_fireworksIIInterval = 0.12f;

	[Header("烟花II：显示连击热场的条件")]
	[Range(1f, 50f)]
	public int m_conditionForShowFireworksII = 10;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitFireworksII();
	}

	public void TryShowComboTips(int p1, int p2)
	{
		int conditionForShowFireworksII = m_conditionForShowFireworksII;
		if (p1 >= conditionForShowFireworksII)
		{
			ShowFloorFireworksII();
			ShowFireworksII();
		}
		else if (p2 >= conditionForShowFireworksII && p1 == 0)
		{
			HideFloorFireworksII(p1: true);
			HideFireworksII(p1: true);
		}
	}

	public void ShowFireworksI(eMusicGamePanelType p1)
	{
		HideFireworksI();
		switch (p1)
		{
		case eMusicGamePanelType.SelectionPanel:
			StartCoroutine("ShowFireworksForSelectionPanel");
			break;
		case eMusicGamePanelType.GamePanel:
			StartCoroutine("ShowFireworksForGamePanel");
			break;
		}
	}

	private IEnumerator ShowFireworksForSelectionPanel()
	{
		for (int i = 0; i <= m_fireworksIRoot.childCount - 1; i++)
		{
			Transform child = m_fireworksIRoot.GetChild(i);
			if (m_fireworksForSelectionPanel.Contains(i))
			{
				CommonUIStateController component = child.GetComponent<CommonUIStateController>();
				if ((bool)component)
				{
					component.SetToUIStateExtra("FireWork");
				}
				yield return new WaitForSeconds(m_fireworksInterval);
			}
			else
			{
				child.gameObject.SetActiveSafely(p2: false);
			}
		}
	}

	private IEnumerator ShowFireworksForGamePanel()
	{
		for (int i = 0; i <= m_fireworksIRoot.childCount - 1; i++)
		{
			Transform child = m_fireworksIRoot.GetChild(i);
			if (m_fireworksForGamePanel.Contains(i))
			{
				CommonUIStateController component = child.GetComponent<CommonUIStateController>();
				if ((bool)component)
				{
					component.SetToUIStateExtra("FireWork");
				}
				yield return new WaitForSeconds(m_fireworksInterval);
			}
			else
			{
				child.gameObject.SetActiveSafely(p2: false);
			}
		}
	}

	public void HideFireworksI()
	{
		StopCoroutine("ShowFireworksForSelectionPanel");
		StopCoroutine("ShowFireworksForGamePanel");
		for (int i = 0; i < m_fireworksIRoot.childCount; i++)
		{
			m_fireworksIRoot.GetChild(i).gameObject.SetActive(value: false);
		}
	}

	public void ShowFireworksII()
	{
		if (m_doFireworksII == null)
		{
			m_doFireworksII = DoShowFireworksII();
			StartCoroutine(m_doFireworksII);
		}
	}

	private IEnumerator DoShowFireworksII()
	{
		int childCount = m_fireworksIIRoot.childCount;
		for (int i = 0; i <= childCount - 1; i++)
		{
			CommonUIStateController component = m_fireworksIIRoot.GetChild(i).GetComponent<CommonUIStateController>();
			if ((bool)component)
			{
				component.SetToUIStateExtra("FireWork");
			}
			if (i == childCount - 1)
			{
				break;
			}
			yield return new WaitForSeconds(m_fireworksIIInterval);
		}
	}

	public void HideFireworksII(bool p1)
	{
		if (m_doFireworksII != null)
		{
			StopCoroutine(m_doFireworksII);
			m_doFireworksII = null;
		}
		for (int i = 0; i < m_fireworksIIRoot.childCount; i++)
		{
			Transform firework = m_fireworksIIRoot.GetChild(i);
			float originalAlpha = (m_fireworksIIAlphas.IsIndexValid(i) ? m_fireworksIIAlphas.get_Item(i) : 1f);
			if (p1)
			{
				TweenCGAlpha tweenCGAlpha = TweenCGAlpha.Tween(firework.gameObject, 0.25f, originalAlpha, 0f, () =>
				{
					firework.gameObject.SetActiveSafely(p2: false);
					firework.gameObject.GetComponent<CanvasGroup>().alpha = originalAlpha;
				});
				tweenCGAlpha.ResetToBeginning();
				tweenCGAlpha.Play();
			}
			else
			{
				firework.gameObject.SetActiveSafely(p2: false);
				firework.gameObject.GetComponent<CanvasGroup>().alpha = originalAlpha;
			}
		}
	}

	private void InitFireworksII()
	{
		m_fireworksIIAlphas.Clear();
		for (int i = 0; i < m_fireworksIIRoot.childCount; i++)
		{
			Transform child = m_fireworksIIRoot.GetChild(i);
			CanvasGroup canvasGroup = child.gameObject.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = child.gameObject.AddComponent<CanvasGroup>();
				canvasGroup.alpha = 1f;
			}
			m_fireworksIIAlphas.Add(canvasGroup.alpha);
			child.gameObject.SetActiveSafely(p2: false);
		}
	}

	public void ShowFloorFireworksI()
	{
		m_floorFireworksIRoot.SetToUIStateExtra("Show", p2: false, p3: false);
		m_floorFireworksIRoot.gameObject.SetActiveSafely(p2: true);
	}

	public void HideFloorFireworksI(bool p1)
	{
		if (p1)
		{
			m_floorFireworksIRoot.SetToUIStateExtra("Close");
		}
		m_floorFireworksIRoot.gameObject.SetActiveSafely(p2: false);
	}

	public void ShowFloorFireworksII()
	{
		m_floorFireworksIIRoot.SetToUIStateExtra("Show", p2: false, p3: false);
		m_floorFireworksIIRoot.gameObject.SetActiveSafely(p2: true);
	}

	public void HideFloorFireworksII(bool p1)
	{
		if (p1)
		{
			m_floorFireworksIIRoot.SetToUIStateExtra("Close");
		}
		m_floorFireworksIIRoot.gameObject.SetActiveSafely(p2: false);
	}
}
