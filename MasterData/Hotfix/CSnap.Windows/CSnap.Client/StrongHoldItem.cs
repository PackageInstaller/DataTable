using System;
using System.Linq;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class StrongHoldItem : MonoBehaviour, IUIItemView
{
	private static float Offset_Rect = 35f;

	private static float Offset_Circle = 1.19f;

	public GameObject go_difficult;

	public GameObject go_completed;

	public Transform trans_selected;

	public GameObject go_selected;

	public Image img_selected;

	public CanvasGroup canvasGroup;

	public GameObject go_txtName;

	public GameObject go_txtTips;

	public UITextMeshPro txt_name;

	public UIList_New list_diff;

	private bool isValid;

	private IUIScreenController _window;

	public bool IsValid
	{
		get
		{
			return isValid;
		}
		set
		{
			if (isValid != value)
			{
				isValid = value;
				if (canvasGroup != null)
				{
					canvasGroup.alpha = (isValid ? 1 : 0);
				}
			}
		}
	}

	public IUIScreenController Window { get; }

	public void Init()
	{
		if (_window == null)
		{
			_window = transform.GetComponentInParent<IUIScreenController>();
		}
		isValid = false;
		if (canvasGroup != null)
		{
			canvasGroup.alpha = 0f;
		}
		InitNormalMap();
	}

	public void Open()
	{
	}

	public void Close()
	{
		list_diff.Clear();
	}

	public void UIUpdate()
	{
	}

	public void UILateUpdate()
	{
	}

	public void UIFixedUpdate()
	{
	}

	private void InitNormalMap()
	{
		UIUtils.SetActive(go_difficult, flag: false);
		UIUtils.SetActive(go_completed, flag: false);
		UIUtils.SetActive(go_selected, flag: false);
		UIUtils.SetActive(go_txtTips, flag: false);
		txt_name.text = string.Empty;
		SetNameColor();
		list_diff.IdleAll();
	}

	public void InitMapWithStrongHold(StrongHoldInstance config)
	{
		UIUtils.SetActive(go_difficult, flag: true);
		UIUtils.SetActive(go_completed, flag: false);
		UIUtils.SetActive(go_txtTips, flag: false);
		UIUtils.SetActive(go_selected, flag: false);
		if (config.Name.HasValue)
		{
			txt_name.SetText((ulong)config.Name.Value);
		}
		else
		{
			txt_name.text = string.Empty;
		}
		int difficulty = config.Difficulty;
		for (int i = 0; i < difficulty; i++)
		{
			list_diff.AddListItem();
		}
	}

	public void SetStrongHoldArea_Circle(Vector2 mapCenter, Vector2 size, Vector2 toRadarScale)
	{
		UIUtils.SetImageAsync(3001, img_selected);
		(float, Vector2) tuple = CalcuMapScale(toRadarScale);
		Transform transform = trans_selected.transform;
		RectTransform obj = go_selected.transform as RectTransform;
		obj.pivot = Vector2.one * 0.5f;
		obj.sizeDelta = size * (Offset_Circle * tuple.Item1);
		obj.localPosition = Vector2.zero;
		transform.localPosition = new Vector2(mapCenter.x - base.transform.localPosition.x, mapCenter.y - base.transform.localPosition.y);
		transform.localScale = tuple.Item2;
	}

	public void SetStrongHoldArea_Rect(Vector2 mapCenter, Vector3 mapRotation, Vector2 size, Vector2 toRadarScale)
	{
		UIUtils.SetImageAsync(3002, img_selected);
		(float, Vector2) tuple = CalcuMapScale(toRadarScale);
		Transform transform = trans_selected.transform;
		RectTransform obj = go_selected.transform as RectTransform;
		obj.pivot = Vector2.one * 0.5f;
		obj.localEulerAngles = mapRotation;
		obj.sizeDelta = size * tuple.Item1 + Vector2.one * Offset_Rect;
		obj.localPosition = Vector2.zero;
		transform.localPosition = new Vector2(mapCenter.x - base.transform.localPosition.x, mapCenter.y - base.transform.localPosition.y);
		transform.localScale = tuple.Item2;
	}

	public void ChangeStrongHoldStat(short flag)
	{
		bool flag2 = (flag & 1) == 1;
		bool flag3 = (flag & 2) == 2;
		UIUtils.SetActive(go_selected, flag2 && !flag3);
		UIUtils.SetActive(go_difficult, !flag3);
		UIUtils.SetActive(go_txtTips, flag3);
		SetNameColor(flag3);
	}

	private void SetNameColor(bool isHalf = false)
	{
		Color color = txt_name.color;
		color.a = (isHalf ? 0.5f : 1f);
		txt_name.color = color;
	}

	private (float factor, Vector2 scale) CalcuMapScale(Vector2 oriScale)
	{
		float num;
		float x;
		float y;
		if (oriScale.x < oriScale.y)
		{
			num = oriScale.x;
			x = 1f;
			y = oriScale.y / num;
		}
		else
		{
			num = oriScale.y;
			x = oriScale.x / num;
			y = 1f;
		}
		Vector2 item = new Vector2(x, y);
		return (factor: num, scale: item);
	}

	public (Vector3 position, float rotation, Vector2 size) CalculateRectangleTransform(Vector2[] points)
	{
		if (points.Length != 4)
		{
			throw new ArgumentException("需要恰好4个点");
		}
		Vector2 vector = points.Aggregate((Vector2 a, Vector2 b) => a + b) / 4f;
		Vector2 vector2 = (points[0] + points[2]) / 2f;
		Vector2 vector3 = (points[1] + points[3]) / 2f;
		if (!Mathf.Approximately(vector2.x, vector3.x) || !Mathf.Approximately(vector2.y, vector3.y))
		{
			throw new ArgumentException("给定的点不能形成一个矩形");
		}
		float x = Vector2.Distance(points[0], points[1]);
		float y = Vector2.Distance(points[1], points[2]);
		return new ValueTuple<Vector3, float, Vector2>(item2: Mathf.Atan2(points[1].y - points[0].y, points[1].x - points[0].x) * 57.29578f, item3: new Vector2(x, y), item1: vector);
	}
}
