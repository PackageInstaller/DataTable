using System;
using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

public class DEffect_ToggleExt : MonoBehaviour
{
	private static readonly string TOGGLE_EFFECT = "UICommon_Toggle";

	public UI2DSprite sliderBg;

	public GameObject slider;

	public UIGrid parent;

	[NonSerialized]
	public GameObject[] swithes;

	private UIWidget[] selects;

	private UIWidget[] unselects;

	private Animation[] _anims;

	private int _index;

	public int Index => _index;

	private void Awake()
	{
		_index = 0;
	}

	public void SwitchTo(int index, Action finish = null, bool noSlideAnim = false)
	{
		if (index < 0 || swithes == null || index >= swithes.Length)
		{
			return;
		}
		if (_index == index)
		{
			if (selects != null && index < selects.Length)
			{
				selects[index].alpha = 1f;
			}
			if (unselects != null && index < unselects.Length)
			{
				unselects[index].alpha = 0f;
			}
			finish?.Invoke();
			return;
		}
		if (selects != null && _index < selects.Length)
		{
			selects[_index].alpha = 0f;
		}
		if (unselects != null && _index < unselects.Length)
		{
			unselects[_index].alpha = 1f;
		}
		if (_anims != null && _index < _anims.Length && _anims[_index] != null)
		{
			_anims[_index].Stop();
		}
		if (slider != null)
		{
			if (noSlideAnim)
			{
				Vector3 localPosition = slider.transform.parent.InverseTransformPoint(swithes[index].transform.position);
				slider.transform.localPosition = localPosition;
				if (index < _anims.Length && _anims != null && index < _anims.Length && _anims[index] != null)
				{
					_anims[index].Play(TOGGLE_EFFECT);
				}
				finish?.Invoke();
			}
			else
			{
				TweenPosition.Begin(slider, 0.15f, slider.transform.parent.InverseTransformPoint(swithes[index].transform.position)).SetOnFinished(() =>
				{
					if (index < _anims.Length && _anims != null && index < _anims.Length && _anims[index] != null)
					{
						_anims[index].Play(TOGGLE_EFFECT);
					}
					finish?.Invoke();
				});
			}
		}
		else
		{
			if (index < _anims.Length && _anims != null && index < _anims.Length && _anims[index] != null)
			{
				_anims[index].Play(TOGGLE_EFFECT);
			}
			finish?.Invoke();
		}
		_index = index;
	}

	public void ResetSliderPos()
	{
		if (!(slider != null) || swithes == null)
		{
			return;
		}
		if (swithes.Length != 0)
		{
			if (_index < swithes.Length && swithes[_index] != null)
			{
				slider.transform.position = swithes[_index].transform.position;
			}
			GLMisc.SetActive(slider.gameObject, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(slider.gameObject, in_enable: false);
		}
	}

	public void Init()
	{
		List<Transform> childList = parent.GetChildList();
		swithes = new GameObject[childList.Count];
		selects = new UIWidget[childList.Count];
		unselects = new UIWidget[childList.Count];
		for (int i = 0; i < childList.Count; i++)
		{
			Transform transform = childList.get_Item(i);
			swithes[i] = transform.gameObject;
			selects[i] = GLMisc.GetChild(swithes[i].transform, "Select").GetComponent<UIWidget>();
			unselects[i] = GLMisc.GetChild(swithes[i].transform, "Unselect").GetComponent<UIWidget>();
		}
		Reposition();
	}

	public void Init(string[] datas, Action<int> action)
	{
		swithes = new GameObject[datas.Length];
		selects = new UIWidget[datas.Length];
		unselects = new UIWidget[datas.Length];
		GLMisc.HideAllChild(parent.transform);
		for (int i = 0; i < datas.Length; i++)
		{
			if (i < parent.transform.childCount)
			{
				swithes[i] = parent.transform.GetChild(i).gameObject;
			}
			else
			{
				swithes[i] = UnityEngine.Object.Instantiate(parent.transform.GetChild(0).gameObject, parent.transform);
			}
			swithes[i].SetActive(value: true);
			selects[i] = GLMisc.GetChild(swithes[i].transform, "Select").GetComponent<UIWidget>();
			unselects[i] = GLMisc.GetChild(swithes[i].transform, "Unselect").GetComponent<UIWidget>();
			GLMisc.SetText(selects[i].transform, "lable_title", datas[i]);
			GLMisc.SetText(unselects[i].transform, "lable_title", datas[i]);
			int index = i;
			GLMisc.AddButtonListener(swithes[i].transform, () =>
			{
				action(index);
			});
		}
		Reposition();
	}

	private void Reposition()
	{
		parent.Reposition();
		if (sliderBg != null)
		{
			sliderBg.width = (int)(parent.cellWidth * (float)swithes.Length);
		}
		if (swithes != null && swithes.Length != 0)
		{
			_anims = new Animation[swithes.Length];
			for (int i = 0; i < swithes.Length; i++)
			{
				if (swithes[i] != null)
				{
					_anims[i] = swithes[i].SafeAddComponent<Animation>();
					AnimationClip animationClip = GLMisc.LoadUIAnimation(TOGGLE_EFFECT);
					if (animationClip != null)
					{
						_anims[i].AddClip(animationClip, TOGGLE_EFFECT);
					}
				}
			}
		}
		if (slider != null && swithes != null)
		{
			if (swithes.Length != 0)
			{
				if (_index < swithes.Length && swithes[_index] != null)
				{
					slider.transform.position = swithes[_index].transform.position;
				}
				GLMisc.SetActive(slider.gameObject, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(slider.gameObject, in_enable: false);
			}
		}
		if (selects != null)
		{
			for (int j = 0; j < selects.Length; j++)
			{
				if (!(selects[j] == null))
				{
					selects[j].alpha = ((j == _index) ? 1 : 0);
				}
			}
		}
		if (unselects == null)
		{
			return;
		}
		for (int k = 0; k < unselects.Length; k++)
		{
			if (!(unselects[k] == null))
			{
				unselects[k].alpha = ((k != _index) ? 1 : 0);
			}
		}
	}
}
