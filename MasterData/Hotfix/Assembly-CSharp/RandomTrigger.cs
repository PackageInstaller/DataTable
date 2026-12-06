using System;
using System.Collections.Generic;
using GameLogic.GameModules.CharacterModule;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class RandomTrigger : MonoBehaviour
{
	public enum Event
	{
		TriggerEnter,
		TriggerExit
	}

	[Serializable]
	public class TriggerData
	{
		public GameObject triggerObject;

		public WorldTrigger worldTrigger;

		public float randomValue;
	}

	public TriggerData[] triggerGroup;

	public int triggerCount;

	public bool destroyAfterEntered = true;

	public bool openRandom = true;

	public int totalRandomCount;

	public float delayTrigger;

	public CharacterTag triggerTag;

	private Collider _col;

	private readonly List<Character> _incomers = new List<Character>();

	private int _initTag;

	private List<TriggerData> selectTriggers = new List<TriggerData>();

	private void Awake()
	{
		_col = GetComponent<Collider>();
		_col.isTrigger = true;
	}

	private void OnDisable()
	{
		for (int num = _incomers.Count - 1; num >= 0; num--)
		{
			CharacterExit(_incomers.get_Item(num), null);
		}
		_incomers.Clear();
	}

	private void OnTriggerEnter(Collider other)
	{
		Character incomer = GetCharacter(other);
		if (incomer != null && !_incomers.Contains(incomer) && triggerTag.Check(incomer.Trait))
		{
			GameTimer.Create(delayTrigger, null, () =>
			{
				CharacterEnter(incomer, other);
			});
		}
	}

	private void OnTriggerExit(Collider other)
	{
		Character character = GetCharacter(other);
		if (character != null && _incomers.Contains(character))
		{
			CharacterExit(character, other);
		}
	}

	private Character GetCharacter(Collider col)
	{
		if (!(col is CharacterController))
		{
			return col.GetComponentInParent<Character>();
		}
		return null;
	}

	private void CharacterEnter(Character incomer, Collider other)
	{
		setRandomTriggerGroup();
		for (int i = 0; i < selectTriggers.Count; i++)
		{
			if (selectTriggers.get_Item(i).worldTrigger != null)
			{
				selectTriggers.get_Item(i).worldTrigger.CharacterEnter(incomer, other);
			}
		}
		_incomers.Add(incomer);
		if (destroyAfterEntered)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void CharacterExit(Character incomer, Collider other)
	{
		for (int i = 0; i < selectTriggers.Count; i++)
		{
			if (selectTriggers.get_Item(i).worldTrigger != null)
			{
				selectTriggers.get_Item(i).worldTrigger.CharacterExit(incomer, other);
			}
		}
		_incomers.Remove(incomer);
	}

	private void setRandomTriggerGroup()
	{
		selectTriggers.Clear();
		if (!openRandom)
		{
			return;
		}
		List<float> list = new List<float>();
		float num = 0f;
		for (int i = 0; i < triggerGroup.Length; i++)
		{
			float randomValue = triggerGroup[i].randomValue;
			num += randomValue;
			list.Add(randomValue);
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
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			for (int k = 0; k < num2; k++)
			{
				list.get_Item(num2) += list.get_Item(k);
			}
		}
		for (int l = 0; l < list.Count; l++)
		{
			list.get_Item(l) /= num;
		}
		int num3 = 0;
		while (num3 < totalRandomCount)
		{
			float num4 = UnityEngine.Random.Range(1E-05f, 1f);
			for (int m = 0; m < list.Count; m++)
			{
				float num5 = list.get_Item(m);
				if (!(num4 > num5))
				{
					selectTriggers.Add(triggerGroup[m]);
					num3++;
					break;
				}
			}
		}
	}
}
