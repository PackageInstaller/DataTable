using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace JL.TerrainVT;

public class FileLoader : MonoBehaviour
{
	[SerializeField]
	private int m_ThreadLimit = 1;

	[SerializeField]
	private FolderType m_FileRoot;

	[SerializeField]
	private string[] m_FilePathStrs;

	private List<LoadRequest> m_RuningRequests = new List<LoadRequest>();

	private List<LoadRequest> m_PendingRequests = new List<LoadRequest>();

	public event Action<LoadRequest, Texture2D[]> OnLoadComplete;

	private void Update()
	{
		if (m_PendingRequests.Count <= 0)
		{
			return;
		}
		Debug.Log(m_RuningRequests.Count);
		if (m_RuningRequests.Count <= m_ThreadLimit)
		{
			m_PendingRequests.Sort((LoadRequest x, LoadRequest y) => x.MipLevel.CompareTo(y.MipLevel));
			LoadRequest loadRequest = m_PendingRequests.get_Item(m_PendingRequests.Count - 1);
			m_PendingRequests.RemoveAt(m_PendingRequests.Count - 1);
			m_RuningRequests.Add(loadRequest);
			StartCoroutine(LoadInResources(loadRequest));
		}
	}

	private IEnumerator Load(LoadRequest request)
	{
		Texture2D[] textures = new Texture2D[m_FilePathStrs.Length];
		for (int i = 0; i < m_FilePathStrs.Length; i++)
		{
			string uri = string.Format(m_FilePathStrs[i], request.PageX >> request.MipLevel, request.PageY >> request.MipLevel, request.MipLevel);
			UnityWebRequest www = UnityWebRequestTexture.GetTexture(uri);
			yield return www.SendWebRequest();
			if (!www.isNetworkError && !www.isHttpError)
			{
				textures[i] = ((DownloadHandlerTexture)www.downloadHandler).texture;
			}
		}
		m_RuningRequests.Remove(request);
		OnLoadComplete?.Invoke(request, textures);
	}

	private IEnumerator LoadInResources(LoadRequest request)
	{
		Texture2D[] textures = new Texture2D[m_FilePathStrs.Length];
		for (int i = 0; i < m_FilePathStrs.Length; i++)
		{
			string path = string.Format(m_FilePathStrs[i], request.PageX >> request.MipLevel, request.PageY >> request.MipLevel, request.MipLevel);
			ResourceRequest resourcesRequest = Resources.LoadAsync<Texture2D>(path);
			Debug.Log("Start Load!");
			while (!resourcesRequest.isDone)
			{
				Debug.Log("Loading...");
				yield return null;
			}
			Texture2D texture2D = resourcesRequest.asset as Texture2D;
			if (texture2D != null)
			{
				textures[i] = texture2D;
			}
		}
		m_RuningRequests.Remove(request);
		OnLoadComplete?.Invoke(request, textures);
	}

	public LoadRequest Request(int x, int y, int mip, int nodeIndex, TileNode node)
	{
		foreach (LoadRequest runingRequest in m_RuningRequests)
		{
			if (runingRequest.PageX == x && runingRequest.PageY == y && runingRequest.MipLevel == mip)
			{
				return null;
			}
		}
		foreach (LoadRequest pendingRequest in m_PendingRequests)
		{
			if (pendingRequest.PageX == x && pendingRequest.PageY == y && pendingRequest.MipLevel == mip)
			{
				return null;
			}
		}
		LoadRequest loadRequest = new LoadRequest(x, y, mip, nodeIndex, node);
		m_PendingRequests.Add(loadRequest);
		return loadRequest;
	}
}
