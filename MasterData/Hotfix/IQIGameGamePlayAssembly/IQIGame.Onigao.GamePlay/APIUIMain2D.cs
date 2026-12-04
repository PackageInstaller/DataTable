using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIMain2D
{
	public static List<int> assetBarItems = new List<int> { 2, 3, 4 };

	public static int Notice_SavePosAndScale = 20150;

	public static int Notice_HideSoulChat = 20151;

	public static int Notice_ShowSoulChat = 20152;

	public static Vector2 GetUnianimQuestionPos(int pos)
	{
		if (pos == 1)
		{
			return new Vector2(286f, 150f);
		}
		return new Vector2(820f, 267f);
	}
}
