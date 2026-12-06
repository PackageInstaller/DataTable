using System;
using UnityEngine;

public class UIRankBuffShowItem : MonoBehaviour
{
	[NonSerialized]
	public int level;

	public float height;

	public float ShowTime;

	public UILabel title;

	public UILabel value;

	public Animation animationNode;

	private float _leftTime;

	public string ShowAnimaName = "CombatRankItemShow";

	public string HideAnimaName = "CombatRankItemHide";

	private Action _finish;

	private void Awake()
	{
		height = NGUIMath.CalculateRelativeWidgetBounds(transform).size.y;
	}

	public void Show(string[] infos, Action finish)
	{
		_finish = finish;
		title.text = ((infos.Length > 1) ? infos[1] : "");
		value.text = ((infos.Length > 2) ? infos[2] : "");
		gameObject.SetActive(value: true);
		_leftTime = ShowTime + animationNode.get_Item(ShowAnimaName).length + animationNode.get_Item(HideAnimaName).length;
		animationNode.Play(ShowAnimaName);
	}

	public void Hide(bool anim = false)
	{
		if (anim)
		{
			animationNode.Play(HideAnimaName);
			Invoke("OnHide", animationNode.get_Item(HideAnimaName).length);
		}
		else
		{
			CancelInvoke("OnHide");
			OnHide();
		}
	}

	private void OnHide()
	{
		animationNode.Stop();
		gameObject.SetActive(value: false);
		_finish?.Invoke();
		_finish = null;
	}

	private void Update()
	{
		if (!(animationNode == null) && !animationNode.isPlaying && _leftTime > 0f)
		{
			_leftTime -= Time.deltaTime;
			if (_leftTime <= 0f)
			{
				Hide(anim: true);
			}
		}
	}
}
