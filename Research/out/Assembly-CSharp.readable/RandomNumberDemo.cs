using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.UtilityTools;
using UnityEngine;

public class RandomNumberDemo : MonoBehaviour
{
	public int[] m_mainArray = new int[5] { 1, 2, 3, 4, 5 };

	public int[] m_subArray = new int[2] { 6, 7 };

	public System.Random m_random = new System.Random();

	public Dictionary<int, int> m_numberWeightCollections;

	private Dictionary<int, int> result = new Dictionary<int, int>();

	private void Start()
	{
		m_numberWeightCollections = new Dictionary<int, int>();
		int num = 30;
		int num2 = 70;
		for (int i = 0; i < m_mainArray.Length; i++)
		{
			m_numberWeightCollections.Add(m_mainArray[i], num / m_mainArray.Length);
		}
		for (int j = 0; j < m_subArray.Length; j++)
		{
			m_numberWeightCollections.Add(m_subArray[j], num2 / m_subArray.Length);
		}
		StartCoroutine(GenerateNumberCoroutine());
	}

	private void Update()
	{
	}

	public IEnumerator GenerateNumberCoroutine()
	{
		for (int i = 0; i < 1000; i++)
		{
			int randomBumberByAccumulateWeight = m_random.GetRandomBumberByAccumulateWeight(m_numberWeightCollections);
			if (!result.ContainsKey(randomBumberByAccumulateWeight))
			{
				result.Add(randomBumberByAccumulateWeight, 1);
			}
			else
			{
				result.get_Item(randomBumberByAccumulateWeight)++;
			}
			Debug.Log("GenerateNumberCoroutine has been excuted for once");
			yield return new WaitForSeconds(1f);
		}
	}

	private void OnApplicationQuit()
	{
		foreach (KeyValuePair<int, int> item in result)
		{
			Debug.Log($"number : {item.Key}, count : {item.Value}");
		}
	}
}
