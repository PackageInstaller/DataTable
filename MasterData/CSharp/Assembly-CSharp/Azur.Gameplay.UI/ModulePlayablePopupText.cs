using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Framework.Managers;
using TMPro;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModulePlayablePopupText : UIModule, IUpdateSystem
{
	protected const string TEXT_ROOT_ACTIVE = "textRootActive";

	protected GameObjectBinderWrapBool m_textRootActive;

	protected const string TEXT_ROOT = "textRoot";

	protected const string TEXT_PREFAB = "textPrefab";

	protected const string PRE_MINIGAME_ADDPOINTS = "pre_minigame_addpoints";

	protected const string PRE_MINIGAME_DEDUCTPOINTS = "pre_minigame_deductpoints";

	protected const string PRE_MINIGAME_MISS_V3 = "pre_minigame_miss_v3";

	protected const string PRE_MINIGAME_MISS_V2 = "pre_minigame_miss_v2";

	protected const string PRE_MINIGAME_GOOD = "pre_minigame_good";

	protected const string PRE_MINIGAME_NORMAL = "pre_minigame_normal";

	protected const string PRE_MINIGAME_PERFECT_V2 = "pre_minigame_perfect_v2";

	protected const string PRE_MINIGAME_WRONG = "pre_minigame_wrong";

	protected const string PRE_MINIGAME_SUCCESS_V2 = "pre_minigame_success_v2";

	protected RectTransform m_textRoot;

	protected RectTransform m_textPrefab;

	protected RectTransform m_preMinigameAddpoints;

	protected RectTransform m_preMinigameDeductpoints;

	protected RectTransform m_preMinigameMissV3;

	protected RectTransform m_preMinigameMissV2;

	protected RectTransform m_preMinigameGood;

	protected RectTransform m_preMinigameNormal;

	protected RectTransform m_preMinigamePerfectV2;

	protected RectTransform m_preMinigameWrong;

	protected RectTransform m_preMinigameSuccessV2;

	private readonly List<(GameObject go, float remainTime)> m_activeTexts = new List<(GameObject, float)>();

	private bool m_Visible;

	private CacheQueue<GameObject> m_textCache;

	public override void BindComponent()
	{
		base.BindComponent();
		m_textRoot = bind.GetComponent<RectTransform>("textRoot");
		m_textPrefab = bind.GetComponent<RectTransform>("textPrefab");
		m_preMinigameAddpoints = bind.GetComponent<RectTransform>("pre_minigame_addpoints");
		m_preMinigameDeductpoints = bind.GetComponent<RectTransform>("pre_minigame_deductpoints");
		m_preMinigameMissV3 = bind.GetComponent<RectTransform>("pre_minigame_miss_v3");
		m_preMinigameMissV2 = bind.GetComponent<RectTransform>("pre_minigame_miss_v2");
		m_preMinigameGood = bind.GetComponent<RectTransform>("pre_minigame_good");
		m_preMinigameNormal = bind.GetComponent<RectTransform>("pre_minigame_normal");
		m_preMinigamePerfectV2 = bind.GetComponent<RectTransform>("pre_minigame_perfect_v2");
		m_preMinigameWrong = bind.GetComponent<RectTransform>("pre_minigame_wrong");
		m_preMinigameSuccessV2 = bind.GetComponent<RectTransform>("pre_minigame_success_v2");
		m_textRootActive = new GameObjectBinderWrapBool("textRootActive", bind);
	}

	public override void Created()
	{
		m_textCache = new CacheQueue<GameObject>("PlayablePopupText_Cache", (GameObject go) =>
		{
			if (go != null)
			{
				Object.Destroy(go);
			}
		}, 20, 10, 5f);
	}

	public override void Destroy()
	{
		m_Visible = false;
		for (int i = 0; i < m_activeTexts.Count; i++)
		{
			(GameObject, float) tuple = m_activeTexts.get_Item(i);
			if (tuple.Item1 != null)
			{
				tuple.Item1.SetActive(value: false);
				m_textCache?.Enqueue(tuple.Item1);
			}
		}
		m_activeTexts.Clear();
		m_textCache?.Dispose();
		m_textCache = null;
		base.Destroy();
	}

	public override void OnShow()
	{
		RefreshVisible();
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is PlayablePopupTextUIOptions playablePopupTextUIOptions)
		{
			if (options != null)
			{
				ClassManager.Free(options);
				options = null;
			}
			base.SetOptions(newOptions);
			if (playablePopupTextUIOptions.hasTextData)
			{
				ShowTextInternal(playablePopupTextUIOptions.screenPos, playablePopupTextUIOptions.uiOffset, playablePopupTextUIOptions.text, playablePopupTextUIOptions.isLangStr, playablePopupTextUIOptions.duration, playablePopupTextUIOptions.popupTextType);
			}
			else if (m_Visible != playablePopupTextUIOptions.visible)
			{
				m_Visible = playablePopupTextUIOptions.visible;
				RefreshVisible();
			}
		}
	}

	private void RefreshVisible()
	{
		if (m_textRootActive.Value != m_Visible)
		{
			m_textRootActive.Value = m_Visible;
		}
	}

	void IUpdateSystem.OnUpdate(float time)
	{
		for (int num = m_activeTexts.Count - 1; num >= 0; num--)
		{
			(GameObject, float) tuple = m_activeTexts.get_Item(num);
			tuple.Item2 -= time;
			if (tuple.Item2 <= 0f)
			{
				ExpireText(tuple.Item1);
				m_activeTexts.RemoveAt(num);
			}
			else
			{
				m_activeTexts.set_Item(num, (tuple.Item1, tuple.Item2));
			}
		}
	}

	private void ShowTextInternal(Vector3 screenPos, Vector2 uiOffset, string text, bool isLangStr, float duration, EPlayablePopupTextType popupTextType)
	{
		RectTransform artPrefab = GetArtPrefab(popupTextType);
		GameObject gameObject;
		if (artPrefab != null)
		{
			gameObject = Object.Instantiate(artPrefab.gameObject, m_textRoot);
		}
		else
		{
			gameObject = Object.Instantiate(m_textPrefab.gameObject, m_textRoot);
			TextMeshProUGUI component = gameObject.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				component.text = text;
			}
		}
		gameObject.transform.localScale = Vector3.one;
		if (ScreenToUIPosition((Vector2)screenPos + uiOffset, m_textRoot, out var uiPos))
		{
			gameObject.GetComponent<RectTransform>().anchoredPosition = uiPos;
			gameObject.SetActive(value: true);
			m_activeTexts.Add((gameObject, duration));
		}
		else
		{
			gameObject.SetActive(value: false);
			m_textCache.Enqueue(gameObject);
		}
	}

	private RectTransform GetArtPrefab(EPlayablePopupTextType type)
	{
		return type switch
		{
			EPlayablePopupTextType.AddPoints => m_preMinigameAddpoints, 
			EPlayablePopupTextType.DeductPoints => m_preMinigameDeductpoints, 
			EPlayablePopupTextType.MissV2 => m_preMinigameMissV2, 
			EPlayablePopupTextType.MissV3 => m_preMinigameMissV3, 
			EPlayablePopupTextType.Good => m_preMinigameGood, 
			EPlayablePopupTextType.Normal => m_preMinigameNormal, 
			EPlayablePopupTextType.Perfect => m_preMinigamePerfectV2, 
			EPlayablePopupTextType.Wrong => m_preMinigameWrong, 
			EPlayablePopupTextType.Success => m_preMinigameSuccessV2, 
			_ => null, 
		};
	}

	private bool ScreenToUIPosition(Vector3 screenPoint, RectTransform uiParent, out Vector2 uiPos)
	{
		uiPos = Vector2.zero;
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(uiParent, screenPoint, CameraManager.uiCamera, out uiPos);
	}

	private void ExpireText(GameObject go)
	{
		go.SetActive(value: false);
		m_textCache?.Enqueue(go);
	}
}
