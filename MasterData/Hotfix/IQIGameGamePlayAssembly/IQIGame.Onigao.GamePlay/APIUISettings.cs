using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUISettings
{
	public static readonly int[] AudioCids_Sfx = new int[3] { 7, 8, 9 };

	public static readonly int[] AudioCids_Voice = new int[1] { 10 };

	public static readonly List<Resolution> PCResolutions = new List<Resolution>
	{
		new Resolution
		{
			width = 3840,
			height = 2160
		},
		new Resolution
		{
			width = 3200,
			height = 1800
		},
		new Resolution
		{
			width = 2560,
			height = 1600
		},
		new Resolution
		{
			width = 2560,
			height = 1440
		},
		new Resolution
		{
			width = 2048,
			height = 1080
		},
		new Resolution
		{
			width = 1920,
			height = 1200
		},
		new Resolution
		{
			width = 1920,
			height = 1080
		},
		new Resolution
		{
			width = 1600,
			height = 900
		},
		new Resolution
		{
			width = 1280,
			height = 720
		},
		new Resolution
		{
			width = 1024,
			height = 540
		}
	};

	public static readonly string PrivateProtocolURL = "https://cdn-sdk.iqigame.com/xqxsdk/agreement/%E6%98%9F%E5%90%AF%E5%85%B4%E7%BD%91%E7%BB%9C%E4%B8%AA%E4%BA%BA%E4%BF%A1%E6%81%AF%E4%BF%9D%E6%8A%A4%E6%94%BF%E7%AD%96.html";

	public static readonly string UserProtocolURL = "https://cdn-sdk.iqigame.com/xqxsdk/agreement/%E6%98%9F%E5%90%AF%E5%85%B4%E7%BD%91%E7%BB%9C%E6%B8%B8%E6%88%8F%E7%94%A8%E6%88%B7%E5%8D%8F%E8%AE%AE.html";

	public static readonly int NoticeCid_LogOut = 20156;

	public static string GetHourText(int hour24)
	{
		return string.Format(UIAPI.GetText(1000216), hour24);
	}
}
