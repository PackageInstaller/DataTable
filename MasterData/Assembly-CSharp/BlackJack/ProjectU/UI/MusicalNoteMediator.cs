using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.RhythmTool;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

[Serializable]
public class MusicalNoteMediator
{
	public MusicGameMarkerData noteInfo;

	public Vector2 pos;

	public float spawnTs;

	public float arrivedTs;

	public float endLifeTs;

	public float endLifeFakeTs;

	public int clickCounter;

	public bool isSpawned;

	public bool isArrived;

	public bool isEnd;

	public MusicalEvaluateType m_pairEvaluate = MusicalEvaluateType.MusicalEvaluateType_Excellent;

	public RectTransform view;

	public RectTransform pair;
}
