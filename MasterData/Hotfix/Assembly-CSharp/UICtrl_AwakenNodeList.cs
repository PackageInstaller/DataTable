using System;
using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UICtrl_AwakenNodeList : MonoBehaviour
{
	public static readonly int CIRCLE_RADIUS = 670;

	public static readonly int CIRCLE_ANGLE = 110;

	public static readonly int CIRCLE_ANGLE_OFFSET = 35;

	public AwakenNodeTouch awakenNodeTouch;

	public UINode_AwakenNode[] awakenNodes;

	private List<GameData_CharacterAwaken> _currentAwakenList;

	public void UpdateAwakenNodeList(List<GameData_CharacterAwaken> list, int awakenLevel, bool showRed)
	{
		_currentAwakenList = list;
		int count = list.Count;
		for (int i = 0; i < awakenNodes.Length; i++)
		{
			if (i < count)
			{
				UINode_AwakenNode uINode_AwakenNode = awakenNodes[i];
				GameData_CharacterAwaken gameData_CharacterAwaken = list.get_Item(i);
				if (uINode_AwakenNode != null)
				{
					uINode_AwakenNode.RefreshPosition(GetAwakenNodePos(i + 1, count));
					uINode_AwakenNode.RefreshData(gameData_CharacterAwaken, i + 1);
					uINode_AwakenNode.RefreshActive(awakenLevel >= gameData_CharacterAwaken.level);
					uINode_AwakenNode.RefreshRed((awakenLevel + 1 == gameData_CharacterAwaken.level) & showRed);
					GLMisc.SetActive(uINode_AwakenNode, in_enable: true);
				}
			}
			else
			{
				GLMisc.SetActive(awakenNodes[i], in_enable: false);
			}
		}
	}

	public void RefreshAwakenNodeEffect(GameData_CharacterAwaken characterAwaken)
	{
		if (_currentAwakenList == null)
		{
			return;
		}
		for (int i = 0; i < _currentAwakenList.Count; i++)
		{
			if (i < awakenNodes.Length)
			{
				awakenNodes[i].RefreshEffect(_currentAwakenList.get_Item(i) == characterAwaken);
			}
		}
	}

	public void PlayAwakenNodeSuccessAnim(GameData_CharacterAwaken characterAwaken)
	{
		if (_currentAwakenList == null)
		{
			return;
		}
		for (int i = 0; i < _currentAwakenList.Count; i++)
		{
			if (i < awakenNodes.Length && _currentAwakenList.get_Item(i) == characterAwaken)
			{
				awakenNodes[i].PlayInteractAnim();
			}
		}
	}

	public void ResetRotation()
	{
		awakenNodeTouch.ResetRotation();
	}

	public void PlayRotateInAnim()
	{
		awakenNodeTouch.PlayRotateInAnim();
	}

	public void PlayRotateOutAnim()
	{
		awakenNodeTouch.PlayRotateOutAnim();
	}

	public void RotateToTargetNode(GameData_CharacterAwaken characterAwaken)
	{
		if (_currentAwakenList == null)
		{
			return;
		}
		int index = 0;
		int count = _currentAwakenList.Count;
		for (int i = 0; i < _currentAwakenList.Count; i++)
		{
			if (_currentAwakenList.get_Item(i) == characterAwaken)
			{
				index = i;
				break;
			}
		}
		awakenNodeTouch.RotateTo(index, count);
	}

	private Vector3 GetAwakenNodePos(int index, int count)
	{
		float num = (float)(360 - CIRCLE_ANGLE_OFFSET) - (float)(CIRCLE_ANGLE * index) / (float)(count + 1);
		float y = (float)CIRCLE_RADIUS * Mathf.Cos(num * (MathF.PI / 180f));
		return new Vector3((float)CIRCLE_RADIUS * Mathf.Sin(num * (MathF.PI / 180f)), y, 0f);
	}
}
