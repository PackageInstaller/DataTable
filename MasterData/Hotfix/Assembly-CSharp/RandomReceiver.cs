using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.WorldModule;
using UnityEngine;

public class RandomReceiver : MonoBehaviour
{
	public enum Event
	{
		TriggerEnter,
		TriggerExit,
		GameObjectEnable,
		GameObjectDisable,
		CharacterGroupEmpty
	}

	public Event receiveEvent;

	public List<ReceiverFunc> funcList = new List<ReceiverFunc>();

	public WorldTrigger.Param[] eventParam = new WorldTrigger.Param[0];

	public float delayResponse;

	public string[] responseName = new string[0];

	public float[] responseRandomValue = new float[0];

	public WorldTrigger.Param[] responseParam = new WorldTrigger.Param[0];

	public bool openRandom = true;

	public int randomCount;

	public int triggerCount;

	private List<ReceiverFunc> selectFuncs = new List<ReceiverFunc>();

	private void OnEnable()
	{
		funcList.Clear();
		for (int i = 0; i < triggerCount; i++)
		{
			ReceiverFunc receiverFunc = ObjectCache<ReceiverFunc>.Get(receiveEvent.ToString());
			receiverFunc?.Init(eventParam[i], delayResponse, responseName[i], responseParam[i]);
			funcList.Add(receiverFunc);
		}
		if (receiveEvent == Event.CharacterGroupEmpty)
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_Character__GroupEmpty>(Callback_CharacterGroupEmpty);
		}
	}

	private void setRandomTriggerGroup()
	{
		selectFuncs.Clear();
		if (!openRandom)
		{
			return;
		}
		List<float> list = new List<float>();
		float num = 0f;
		for (int i = 0; i < triggerCount; i++)
		{
			float num2 = responseRandomValue[i];
			num += num2;
			list.Add(num2);
		}
		if (num <= 0f)
		{
			num = 10000f;
			float value = num / (float)list.Count;
			for (int j = 0; j < list.Count; j++)
			{
				list.set_Item(j, value);
			}
		}
		for (int num3 = list.Count - 1; num3 >= 0; num3--)
		{
			for (int k = 0; k < num3; k++)
			{
				list.get_Item(num3) += list.get_Item(k);
			}
		}
		for (int l = 0; l < list.Count; l++)
		{
			list.get_Item(l) /= num;
		}
		int num4 = 0;
		while (num4 < randomCount)
		{
			float num5 = Random.Range(1E-05f, 1f);
			for (int m = 0; m < list.Count; m++)
			{
				float num6 = list.get_Item(m);
				if (!(num5 > num6))
				{
					selectFuncs.Add(funcList.get_Item(m));
					num4++;
					break;
				}
			}
		}
	}

	private void OnDisable()
	{
		if (receiveEvent == Event.CharacterGroupEmpty)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__GroupEmpty>(Callback_CharacterGroupEmpty);
		}
		for (int i = 0; i < funcList.Count; i++)
		{
			funcList.get_Item(i).Dispose();
			ObjectCache<ReceiverFunc>.Recycle(funcList.get_Item(i));
		}
	}

	private void Update()
	{
		if (receiveEvent == Event.GameObjectEnable || receiveEvent == Event.GameObjectDisable)
		{
			for (int i = 0; i < funcList.Count; i++)
			{
				funcList.get_Item(i).Update();
			}
		}
	}

	private void Message_TriggerEnter()
	{
		List<ReceiverFunc> list;
		if (openRandom)
		{
			setRandomTriggerGroup();
			list = selectFuncs;
		}
		else
		{
			list = funcList;
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num = funcList.IndexOf(list.get_Item(i));
			if (num >= 0 && num < responseParam.Length)
			{
				list.get_Item(i)?.Response(null);
			}
		}
	}

	private void Message_TriggerExit()
	{
		List<ReceiverFunc> list;
		if (openRandom)
		{
			setRandomTriggerGroup();
			list = selectFuncs;
		}
		else
		{
			list = funcList;
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num = funcList.IndexOf(list.get_Item(i));
			if (num >= 0 && num < responseParam.Length)
			{
				list.get_Item(i)?.Response(null);
			}
		}
	}

	private void Callback_CharacterGroupEmpty(string code, Character lastCharacter)
	{
		List<ReceiverFunc> list;
		if (openRandom)
		{
			setRandomTriggerGroup();
			list = selectFuncs;
		}
		else
		{
			list = funcList;
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num = funcList.IndexOf(list.get_Item(i));
			if (num >= 0 && num < eventParam.Length && eventParam[num].GetString(0).Contains(code))
			{
				list.get_Item(i)?.Response(code);
			}
		}
	}
}
