using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PuzzleBehaviorController : MonoBehaviour
{
	public EPuzzle2DPartsType type;

	public List<PuzzlePartsBehaviorController> parts = new List<PuzzlePartsBehaviorController>();

	[HideInInspector]
	[SerializeField]
	public List<Renderer> renderers = new List<Renderer>();

	public ExRawImage bg;

	public RectTransform roleParent;

	public ExText talkText;

	public ExText talkSpeakerName;

	public ExButton talkButton;

	public RectTransform optionParent;

	public GameObject optionPrefab;

	public GameObject nextGameObject;

	public GameObject itemGameObject;

	public ExImage itemImage;

	public ExCanvas roleCanvas;

	public ExButton doorButton;

	private readonly Dictionary<int, PuzzlePartsBehaviorController> _partsDict = new Dictionary<int, PuzzlePartsBehaviorController>();

	private Action<int, PuzzlePartsBehaviorController> _onPartSelected;

	private Action _onDoorClicked;

	private Action _onTalkClicked;

	private void OnEnable()
	{
		_partsDict.Clear();
		foreach (PuzzlePartsBehaviorController part in parts)
		{
			_partsDict.set_Item(part.cid, part);
			part.Register(OnPartSelected);
		}
		if ((bool)doorButton)
		{
			doorButton.onClick.RemoveAllListeners();
			doorButton.onClick.AddListener(OnDoorClicked);
		}
		if ((bool)talkButton)
		{
			talkButton.onClick.RemoveAllListeners();
			talkButton.onClick.AddListener(OnTalkClicked);
		}
	}

	public void RegisterOnPartClicked(Action<int, PuzzlePartsBehaviorController> onPartClicked)
	{
		_onPartSelected = onPartClicked;
	}

	public void RegisterOnDoorClicked(Action onDoorClicked)
	{
		_onDoorClicked = onDoorClicked;
	}

	public void RegisterOnTalkClicked(Action onTalkClicked)
	{
		_onTalkClicked = onTalkClicked;
	}

	public PuzzlePartsBehaviorController GetParts(int cid)
	{
		if (_partsDict.TryGetValue(cid, out var value))
		{
			return value;
		}
		return null;
	}

	private void OnPartSelected(int cid)
	{
		_onPartSelected?.Invoke(cid, GetParts(cid));
	}

	private void OnDoorClicked()
	{
		_onDoorClicked?.Invoke();
	}

	private void OnTalkClicked()
	{
		_onTalkClicked?.Invoke();
	}
}
