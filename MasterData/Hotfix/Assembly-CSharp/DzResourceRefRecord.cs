using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DzResourceRefRecord
{
	public readonly bool allowEditor;

	public string path = string.Empty;

	[SerializeField]
	private List<Mesh> listMesh = new List<Mesh>();

	[SerializeField]
	private List<Texture> listTexture = new List<Texture>();

	[SerializeField]
	private List<Material> listMaterial = new List<Material>();

	[SerializeField]
	private HashSet<string> dependPathHashSet = new HashSet<string>();

	public void CBLHOPBGJDL(GameObject PDPDNNHGBML)
	{
		List<UnityEngine.Object> list = CHOKJFOAALI.MDMENENBHIE<UnityEngine.Object>(PDPDNNHGBML);
		if (list != null)
		{
			KGMHJINBNED();
			for (int i = 0; i < list.Count; i++)
			{
				UnityEngine.Object fIAKJHPGHIA = list.get_Item(i);
				IOBENOIMPFL<Mesh>(fIAKJHPGHIA);
				IOBENOIMPFL<Texture>(fIAKJHPGHIA);
				IOBENOIMPFL<Material>(fIAKJHPGHIA);
			}
		}
	}

	private bool IOBENOIMPFL<T>(UnityEngine.Object FIAKJHPGHIA)
	{
		if (FIAKJHPGHIA is T item)
		{
			List<T> list = JEBLGNEJBOK<T>();
			if (list == null)
			{
				return false;
			}
			list.Add(item);
			return true;
		}
		return false;
	}

	private void KGMHJINBNED()
	{
		listMesh?.Clear();
		listTexture?.Clear();
		listMaterial?.Clear();
		dependPathHashSet.Clear();
	}

	public List<UnityEngine.Object> MIAGCMEBKBE()
	{
		List<UnityEngine.Object> list = new List<UnityEngine.Object>();
		foreach (Mesh item in listMesh)
		{
			list.Add(item);
		}
		foreach (Texture item2 in listTexture)
		{
			list.Add(item2);
		}
		foreach (Material item3 in listMaterial)
		{
			list.Add(item3);
		}
		return list;
	}

	public DzResourceRefRecord(string HDBFGMFFHOE)
	{
		path = HDBFGMFFHOE;
	}

	private List<T> JEBLGNEJBOK<T>()
	{
		if (typeof(T) == typeof(Mesh))
		{
			return listMesh as List<T>;
		}
		if (typeof(T) == typeof(Texture))
		{
			return listTexture as List<T>;
		}
		if (typeof(T) == typeof(Material))
		{
			return listMaterial as List<T>;
		}
		return null;
	}
}
