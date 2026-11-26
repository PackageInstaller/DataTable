using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Unity.Mathematics;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleHomeScience : UIModule
{
	private TimerComponent m_timerComponent;

	private RectTransform m_flyParent;

	private AnimationCurve m_curveX;

	private AnimationCurve m_curveY;

	private Tween m_tweenCore;

	private List<GameObject> m_flyExpItems = new List<GameObject>();

	private Dictionary<string, bool> m_redDotDic;

	private LAnimation m_expAnim;

	private LAnimationCurveHolder m_curveHolder;

	private RectTransform m_expFlyNode;

	private RectTransform m_trans_reddot;

	public override void Created()
	{
		InitBindComponents();
		m_timerComponent = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		m_flyParent = m_expFlyNode;
		m_curveX = m_curveHolder.curves.get_Item(0);
		m_curveY = m_curveHolder.curves.get_Item(1);
		RegisterRedDot(m_trans_reddot, "HomeScience");
		LuaShitManager.L_HomeManager.DoMgrAddListenerFunc<LuaTable>("cropPlayExp", OnPlayCropExp);
	}

	public override void OnClose()
	{
		m_timerComponent?.ClearTimer();
		m_timerComponent = null;
		KillExpTween();
		LuaShitManager.L_HomeManager.DoMgrRemoveListenerFunc<LuaTable>("cropPlayExp", OnPlayCropExp);
	}

	public void KillExpTween()
	{
		if (m_tweenCore != null)
		{
			m_tweenCore.Kill();
		}
	}

	public void OnPlayCropExp(LuaTable param)
	{
		int systemId = 702;
		if (StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(systemId))
		{
			AddExpFly(param.Get<string, Vector3>("pos"), param.Get<string, int>("num"));
		}
	}

	public void AddExpFly(Vector3 worldPos, int num)
	{
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(CameraManager.mainCamera, worldPos);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_flyParent, screenPoint, CameraManager.uiCamera, out var localPoint);
		num = math.clamp(num, 1, 10);
		for (int i = 1; i <= num; i++)
		{
			GameObject item = GetFlyItem();
			item.ActiveTrans(isActive: false);
			int num2 = UnityEngine.Random.Range(0, 360);
			item.transform.Find("Root").SetEulerAngles(0f, 0f, -num2);
			item.transform.Find("Root/Item").SetEulerAngles(0f, 0f, num2);
			item.transform.Find("Root/Item/Icon").GetComponent<LRawImage>().uvRect = new Rect((float)UnityEngine.Random.Range(0, 3) * 0.33f, (float)UnityEngine.Random.Range(0, 3) * 0.33f, 0.33f, 0.33f);
			float num3 = (float)UnityEngine.Random.Range(95, 106) / 100f;
			RectTransform rectTrans = item.GetComponent<RectTransform>();
			rectTrans.SetAnchoredPosition(localPoint.x, localPoint.y);
			rectTrans.SetScale(num3, num3, 1f);
			int index = i;
			m_timerComponent.AddTimerOnce(item.name, (float deltaTime) =>
			{
				item.ActiveTrans(isActive: true);
				float dt = 0.165f / (float)num;
				m_timerComponent.AddTimerOnce(item.name + "tween", (float num4) =>
				{
					rectTrans.DOLocalMoveX(0f, 1.667f - dt * (float)(num - index)).SetTarget(item).SetEase(m_curveX);
					item.transform.Find("Root").DOLocalRotate(Vector3.zero, 1f);
					rectTrans.DOLocalMoveY(0f, 1.667f).SetTarget(item).SetEase(m_curveY)
						.onComplete = () =>
					{
						ReturnFlyItem(item);
					};
				}, 0.333f);
				m_timerComponent.AddTimerOnce(item.name + "done", (float num4) =>
				{
					if (index < num)
					{
						m_expAnim.playAnimation = "anim_homelevel_lvbg_add";
					}
					if (index == num)
					{
						m_expAnim.playAnimation = "anim_homelevel_lvbg_addout";
					}
				}, 1.5f + 0.6f / (float)(num - 1) * (float)(index + 1));
			}, (float)i * 0.033f);
		}
	}

	public GameObject GetFlyItem()
	{
		int count = m_flyExpItems.Count;
		if (count > 0)
		{
			GameObject result = m_flyExpItems.get_Item(count - 1);
			m_flyExpItems.RemoveAt(count - 1);
			return result;
		}
		return PrefabManager.Instance.Instantiate("UI/UIEffect/Home/pre_cell_expFly.prefab", m_flyParent);
	}

	public void ReturnFlyItem(GameObject item)
	{
		m_timerComponent.AddTimerOnce(item.name, (float deltaTime) =>
		{
			item.ActiveTrans(isActive: false);
			m_flyExpItems.Add(item);
		}, 0.5f);
	}

	public void RegisterRedDot(RectTransform node, string key)
	{
		LuaShitManager.L_ReddotManager.DoAction("registerReddot", node, key);
		if (m_redDotDic == null)
		{
			m_redDotDic = new Dictionary<string, bool>();
		}
		m_redDotDic.set_Item(key, true);
	}

	public new void DisposeRedDot()
	{
		if (m_redDotDic == null)
		{
			return;
		}
		foreach (KeyValuePair<string, bool> item in m_redDotDic)
		{
			string key = item.Key;
			LuaShitManager.L_ReddotManager.DoAction("unregisterReddotByKey", key);
		}
		m_redDotDic.Clear();
	}

	private void InitBindComponents()
	{
		m_expAnim = bind.GetComponent<LAnimation>("expAnim");
		m_curveHolder = bind.GetComponent<LAnimationCurveHolder>("curveHolder");
		m_expFlyNode = bind.GetComponent<RectTransform>("expFlyNode");
		m_trans_reddot = bind.GetComponent<RectTransform>("trans_reddot");
		m_expAnim.playAnimation = "";
	}
}
