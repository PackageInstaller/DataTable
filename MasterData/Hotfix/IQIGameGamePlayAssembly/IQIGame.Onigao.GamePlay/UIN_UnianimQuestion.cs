using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_UnianimQuestion : UIBaseNode
{
	protected class UIB_UIUnianimQuestion
	{
		public GameObject questionItem { get; protected set; }

		public RectTransform questionPanel { get; protected set; }

		public ExButton btn_Close { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("questionItem", out var value);
			questionItem = value;
			__binding.TryGetVariableValue<RectTransform>("questionPanel", out var value2);
			questionPanel = value2;
			__binding.TryGetVariableValue<ExButton>("btn_Close", out var value3);
			btn_Close = value3;
		}
	}

	private struct QuestionItemData
	{
		public string question;

		public int action;

		public int formId;

		public bool isTimer;
	}

	private List<QuestionItemData> _questions = new List<QuestionItemData>();

	private int _curUniAnim;

	private bool _isHandlingQuestion;

	private Action<int> _openTimerHandler;

	private ListScrollAdapter<UIN_UniAnimQuestionItem> _itemList;

	protected UIB_UIUnianimQuestion ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIUnianimQuestion();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_itemList = InitListScroll<UIN_UniAnimQuestionItem>(ui.questionItem, OnQuestionItemChanged);
	}

	protected override void AddUGUIListener()
	{
		base.AddUGUIListener();
		ui.btn_Close.onClick.AddListener(Hide);
	}

	protected override void OnShow()
	{
		_isHandlingQuestion = false;
	}

	protected override void OnHide()
	{
		_questions?.Clear();
		_isHandlingQuestion = false;
	}

	protected override void OnDispose()
	{
		_openTimerHandler = null;
	}

	public void SetOpenTimerHandler(Action<int> openTimerHandler)
	{
		_openTimerHandler = openTimerHandler;
	}

	public void ShowQuestion(int uniAnimGuid, Vector2 pos = default(Vector2))
	{
		if (pos != default(Vector2))
		{
			ui.questionPanel.anchoredPosition = pos;
		}
		Show();
		_curUniAnim = uniAnimGuid;
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(uniAnimGuid);
		_questions.Clear();
		if (uniAnim == null)
		{
			_itemList.RefillCells(0);
			return;
		}
		int formId = uniAnim.formId;
		if (formId > 0)
		{
			CfgUniAnimForm cfgUniAnimForm = TableCenter.uniAnimForm.Get(formId);
			for (int i = 0; i < cfgUniAnimForm.Question.Count; i++)
			{
				if (!string.IsNullOrEmpty(cfgUniAnimForm.Question.get_Item(i)))
				{
					_questions.Add(new QuestionItemData
					{
						question = cfgUniAnimForm.Question.get_Item(i),
						action = cfgUniAnimForm.QuestionAction.get_Item(i),
						formId = cfgUniAnimForm.QuestionForm.get_Item(i),
						isTimer = false
					});
				}
			}
			if (uniAnim.CanStartTimer())
			{
				_questions.Add(new QuestionItemData
				{
					question = APIUIGirl.QuestionTimer,
					isTimer = true
				});
			}
		}
		_itemList.RefillCells(_questions.Count);
	}

	private void OnQuestionItemChanged(UIN_UniAnimQuestionItem item, int index)
	{
		item.SetQuestion(_questions.get_Item(index).question, index, OnClickQuestion);
	}

	private void OnClickQuestion(int index)
	{
		if (_isHandlingQuestion)
		{
			return;
		}
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(_curUniAnim);
		if (uniAnim != null)
		{
			QuestionItemData questionItemData = _questions.get_Item(index);
			if (questionItemData.isTimer)
			{
				_isHandlingQuestion = true;
				if (uniAnim.TryStartTimer())
				{
					Hide();
					_openTimerHandler?.Invoke(_curUniAnim);
				}
				else
				{
					_isHandlingQuestion = false;
				}
				return;
			}
			if (questionItemData.formId > 0)
			{
				uniAnim.SwitchForm(questionItemData.formId, questionItemData.action);
			}
			else if (questionItemData.action > 0)
			{
				uniAnim.PlayQuestionAction(questionItemData.action);
			}
		}
		Hide();
	}
}
