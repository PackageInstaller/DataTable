using System;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public static class AssetBundleUtility
{
	private static readonly byte[] abKey = Encoding.ASCII.GetBytes("8Yyq9yF7XmyxRyl3");

	public static void SetAssetBundleDecryptKey(string assetbundleKey)
	{
		MethodInfo method = typeof(AssetBundle).GetMethod("SetAssetBundleDecryptKey", BindingFlags.Static | BindingFlags.Public);
		if (string.IsNullOrEmpty(assetbundleKey))
		{
			method?.Invoke(null, new object[1]);
			return;
		}
		method?.Invoke(null, new object[1] { assetbundleKey });
	}

	public static string GetAssetBundleKey()
	{
		byte[] array = new byte[abKey.Length];
		Array.Copy(abKey, array, abKey.Length);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] ^= (byte)(abKey[i] ^ array[i]);
			array[i] ^= (byte)i;
		}
		using MD5 mD = MD5.Create();
		byte[] array2 = mD.ComputeHash(array);
		string text = "";
		for (int j = 0; j < 8; j++)
		{
			text += array2[j].ToString("x2");
		}
		return text;
	}
}
