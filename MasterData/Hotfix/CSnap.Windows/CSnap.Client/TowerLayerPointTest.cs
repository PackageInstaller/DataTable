using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class TowerLayerPointTest : UIComponentBase
{
	private int _seed = 666;

	private int _numberOfPositions = 3;

	private float _scaleForSelected = 1.1f;

	private float _scaleForOthers = 0.8f;

	private List<GameObject> pointGO;

	public void InitPoints(int layer)
	{
		pointGO = CollectionPool<List<GameObject>, GameObject>.Get();
		System.Random random = new System.Random(_seed + layer);
		RectTransform component = GetComponent<RectTransform>();
		Vector2[] array = new Vector2[_numberOfPositions];
		for (int i = 0; i < _numberOfPositions; i++)
		{
			array[i] = new Vector2((float)(random.NextDouble() * (double)component.rect.width) + component.rect.xMin, (float)(random.NextDouble() * (double)component.rect.height) + component.rect.yMin);
		}
		int num = random.Next(0, _numberOfPositions);
		for (int j = 0; j < _numberOfPositions; j++)
		{
			GameObject gameObject = transform.GetChild(j).gameObject;
			RectTransform component2 = gameObject.GetComponent<RectTransform>();
			component2.anchoredPosition = array[j];
			float num2 = ((j == num) ? _scaleForSelected : _scaleForOthers);
			component2.localScale = new Vector3(num2, num2, num2);
			gameObject.GetComponent<Animation>().Play((j == num) ? "Ani_TowerTest_DecItemSel" : "Ani_TowerTest_DecItem");
		}
	}
}
