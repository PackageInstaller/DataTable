using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using LogEngine;

public class AKDLOBBNMIM
{
	public OBDMFLALOEH CPBEPKJCFKG;

	private List<Dictionary<string, int>> JAPFIIECINE;

	public List<Dictionary<string, int>> NMHHAPAKAHD
	{
		get
		{
			if (CPBEPKJCFKG == null)
			{
				return null;
			}
			if (JAPFIIECINE != null)
			{
				return JAPFIIECINE;
			}
			List<Dictionary<string, int>> list = new List<Dictionary<string, int>>();
			RepeatedField<string> repeatedField = CPBEPKJCFKG.GHLHHEBMMLF;
			if (repeatedField == null || repeatedField.Length == 0)
			{
				return null;
			}
			foreach (string item in repeatedField)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				string[] array = item.Split(FOLNGIKNDAM.BMBICLNFCJL);
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
					if (array2.Length == 2)
					{
						string text = array2[0];
						if (i == 0)
						{
							int num = text.IndexOf("Canvas/", StringComparison.CurrentCulture);
							if (num != -1)
							{
								text = text.Substring(num + 7);
							}
						}
						string key = text.Replace("[Platform]", GameRoot.Instance.AdapterPlatform.ToString());
						dictionary.set_Item(key, int.Parse(array2[1]));
					}
					else
					{
						LoggerHelper.Error($"[Tutorial - System] GroupId: {CPBEPKJCFKG.IHCHOJFOAAJ} 引导字段tab_paths格式错误 {item}");
					}
				}
				list.Add(dictionary);
			}
			JAPFIIECINE = list;
			return JAPFIIECINE;
		}
	}

	public AKDLOBBNMIM(OBDMFLALOEH DMLAAAJAFLL)
	{
		CPBEPKJCFKG = DMLAAAJAFLL;
		JAPFIIECINE = null;
	}

	public override string ToString()
	{
		return "GroupId" + CPBEPKJCFKG.IHCHOJFOAAJ;
	}
}
