using System;
using System.Collections;
using UnityEngine;

namespace Lens.Framework.UI;

[RequireComponent(typeof(LTableViewCell), typeof(LAnimation))]
public class LTableViewCellAnim : MonoBehaviour
{
	[Header("行延时")]
	public float rowDelay;

	[Header("列延时")]
	public float colDelay;

	[Header("整体延迟")]
	public float globalDelay;

	private Action animEndCallback;

	private LAnimation m_AnimationComp;

	[Header("隐藏动画")]
	public string hideAnim;

	[Header("显示动画")]
	public string showAnim;

	private LTableViewCell m_TableViewCell;

	private Animation animation;

	private LAnimation animationComp => m_AnimationComp ?? (m_AnimationComp = GetComponent<LAnimation>());

	private LTableViewCell tableViewCell => m_TableViewCell ?? (m_TableViewCell = GetComponent<LTableViewCell>());

	private Animation m_Animation => animation ?? (animation = GetComponent<Animation>());

	private void OnEnable()
	{
		if ((bool)tableViewCell)
		{
			tableViewCell.cellUnuseCallback += OnUnused;
			tableViewCell.cellUseCallback += OnUse;
		}
	}

	private void OnDisable()
	{
		if ((bool)tableViewCell)
		{
			tableViewCell.cellUnuseCallback -= OnUnused;
			tableViewCell.cellUseCallback -= OnUse;
		}
	}

	public void OnUse(int visibleItemIdx, int constraintCount, bool isStart, Action callback = null)
	{
		if (!string.IsNullOrEmpty(hideAnim) && m_Animation.enabled)
		{
			AnimationState animationState = m_Animation.get_Item(hideAnim);
			m_Animation.Play(hideAnim);
			animationState.time = animationState.length;
			m_Animation.Sample();
			if (!m_Animation.isPlaying)
			{
				m_Animation.Stop();
			}
		}
		animEndCallback = callback;
		int num = ((visibleItemIdx % constraintCount == 0) ? constraintCount : (visibleItemIdx % constraintCount));
		int num2 = (visibleItemIdx - 1) / constraintCount;
		int num3 = (isStart ? (constraintCount - num) : num);
		StartCoroutine(PlayAnim(rowDelay * (float)num2 + (float)num3 * colDelay + globalDelay));
	}

	public void OnUnused()
	{
		if (hideAnim != string.Empty)
		{
			animationComp.playAnimation = hideAnim;
		}
	}

	private IEnumerator PlayAnim(float delay)
	{
		if (!(showAnim == string.Empty))
		{
			yield return new WaitForSeconds(delay);
			animEndCallback?.Invoke();
			animationComp.playAnimation = showAnim;
		}
	}
}
