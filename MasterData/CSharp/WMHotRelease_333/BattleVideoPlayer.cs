using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class BattleVideoPlayer
{
	private float _videoTime;

	private List<UnitInfo> _unitInfo = new List<UnitInfo>();

	private Queue<VideoEventData> _event = new Queue<VideoEventData>();

	private Queue<int> _randomSeed = new Queue<int>();

	private UnitSelectEventCallBack _onSelect;

	private bool _videoFinish;

	public void InitVideoData(string path)
	{
		StreamReader streamReader = new StreamReader(path);
		string text = streamReader.ReadToEnd();
		string[] array = text.Split('#');
		VideoEventData[] array2 = new VideoEventData[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].ToString();
			string[] strArr = text2.Split('$');
			VideoEventData eventData = GetEventData(strArr);
			array2[eventData.Index] = eventData;
		}
		for (int j = 0; j < array2.Length; j++)
		{
			_event.Enqueue(array2[j]);
		}
	}

	private VideoEventData GetEventData(string[] strArr)
	{
		string typeName = "VideoData" + (BattleVideoRecord.VideoDataType)int.Parse(strArr[2])/*cast due to constrained. prefix*/;
		VideoEventData videoEventData = Activator.CreateInstance(Type.GetType(typeName)) as VideoEventData;
		if (videoEventData == null)
		{
			return videoEventData;
		}
		videoEventData.Init(strArr);
		if (videoEventData.DataType == BattleVideoRecord.VideoDataType.UnitInfo)
		{
			VideoDataUnitInfo videoDataUnitInfo = videoEventData as VideoDataUnitInfo;
			_unitInfo.Add(videoDataUnitInfo.GetUnitInfo());
		}
		if (videoEventData.DataType == BattleVideoRecord.VideoDataType.RandomSeed)
		{
			VideoDataRandomSeed videoDataRandomSeed = videoEventData as VideoDataRandomSeed;
			_randomSeed.Enqueue(videoDataRandomSeed.GetSeed());
		}
		return videoEventData;
	}

	public void OnBattleStart()
	{
		BattleUI.inst.ClickMask.SetActive(value: true);
		BaseBattleScene.inst.StartCoroutine(RunVideo());
	}

	public void RegistUnitSelectCallBack(UnitSelectEventCallBack onSelect)
	{
		_onSelect = onSelect;
	}

	public void UnregistUnitSelectCallBack()
	{
		_onSelect = null;
	}

	public int GetRandomSeed()
	{
		return _randomSeed.Dequeue();
	}

	public IReadOnlyList<UnitInfo> GetUnitInfo()
	{
		return _unitInfo;
	}

	public void Clear()
	{
		_unitInfo.Clear();
		_event.Clear();
		_randomSeed.Clear();
		_onSelect = null;
	}

	private IEnumerator RunVideo()
	{
		while (_event.Count > 0)
		{
			yield return new WaitForEndOfFrame();
			_videoTime += Time.deltaTime;
			VideoEventData currentData = _event.Peek();
			while (_videoTime >= currentData.Time)
			{
				_event.Dequeue();
				currentData.Excute();
				if (_event.Count == 0)
				{
					break;
				}
				currentData = _event.Peek();
			}
		}
		if (_videoFinish)
		{
			AlertManager.ShowModalWithOnlyOk("录像播放完毕", () =>
			{
				GameCtrl.inst.ForceBattleComplete(Scenes.MainScene);
			}, string.Empty);
		}
		else
		{
			AlertManager.ShowModalWithOnlyOk("录像数据播放完了,但是没有Finish事件", () =>
			{
				GameCtrl.inst.ForceBattleComplete(Scenes.MainScene);
			}, string.Empty);
		}
	}

	public void SetVideoFinish()
	{
		_videoFinish = true;
	}

	public void OnExcuteUnitSelect(UnitSelectEventType type, object data, GridVector clickPos)
	{
		_onSelect(type, data, clickPos);
	}
}
