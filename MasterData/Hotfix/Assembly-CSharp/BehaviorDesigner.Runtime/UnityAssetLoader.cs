using System;
using System.Collections.Generic;
using System.Threading;
using CommonFrameWork;
using Google.Protobuf;
using UnityEngine;

namespace BehaviorDesigner.Runtime;

internal class UnityAssetLoader : MonoBehaviour, IAssetLoader
{
	private struct LoadTreeRequest
	{
		public string AssetPath;

		public TaskSerializationData Data;

		public bool bLoadFinish;
	}

	private readonly ManualResetEvent manualResetEvent = new ManualResetEvent(initialState: true);

	private bool m_needLoadAssetInMainThread;

	private bool m_ThreadWait;

	private readonly List<LoadTreeRequest> m_LoadTreeRequests = new List<LoadTreeRequest>(32);

	private int m_mainThreadId;

	private void Awake()
	{
		BehaviorTree.SetAssetLoader(this);
		m_mainThreadId = Environment.CurrentManagedThreadId;
	}

	public void Update()
	{
		if (!m_needLoadAssetInMainThread)
		{
			return;
		}
		lock (m_LoadTreeRequests)
		{
			for (int num = m_LoadTreeRequests.Count - 1; num >= 0; num--)
			{
				LoadTreeRequest value = m_LoadTreeRequests.get_Item(num);
				if (value.bLoadFinish)
				{
					break;
				}
				byte[] array = RawFileSystemLoadBtFile(value.AssetPath);
				value.bLoadFinish = true;
				if (array == null)
				{
					Debug.LogError("load BT failed, Path=" + value.AssetPath);
				}
				value.Data = LoadTaskSerializationData(array);
				m_LoadTreeRequests.set_Item(num, value);
			}
			m_needLoadAssetInMainThread = false;
		}
		manualResetEvent.Set();
	}

	public void ReleaseLoadedAsset()
	{
		m_LoadTreeRequests.Clear();
	}

	public BehaviorSource LoadBehaviorSource(string path, BehaviorSource parentSource)
	{
		TaskSerializationData taskSerializationData = null;
		bool flag = false;
		while (true)
		{
			lock (m_LoadTreeRequests)
			{
				bool flag2 = false;
				bool flag3 = false;
				foreach (LoadTreeRequest loadTreeRequest in m_LoadTreeRequests)
				{
					if (loadTreeRequest.AssetPath == path)
					{
						taskSerializationData = loadTreeRequest.Data;
						flag2 = true;
						flag3 = loadTreeRequest.bLoadFinish;
						break;
					}
				}
				if (taskSerializationData != null)
				{
					break;
				}
				if (flag)
				{
					if (m_ThreadWait | flag3)
					{
						return null;
					}
					goto IL_0125;
				}
				flag = true;
				if (flag2)
				{
					goto IL_0106;
				}
				bool flag4;
				if (m_mainThreadId == Environment.CurrentManagedThreadId)
				{
					byte[] treeBytes = RawFileSystemLoadBtFile(path);
					taskSerializationData = LoadTaskSerializationData(treeBytes);
					flag4 = true;
				}
				else
				{
					byte[] treeBytes2 = RawFileSystemLoadBtFile(path);
					taskSerializationData = LoadTaskSerializationData(treeBytes2);
					flag4 = taskSerializationData != null;
				}
				m_LoadTreeRequests.Add(new LoadTreeRequest
				{
					AssetPath = path,
					bLoadFinish = flag4,
					Data = taskSerializationData
				});
				if (!flag4)
				{
					goto IL_0106;
				}
				goto end_IL_000d;
				IL_0106:
				manualResetEvent.Reset();
				m_needLoadAssetInMainThread = true;
				goto IL_0125;
				end_IL_000d:;
			}
			break;
			IL_0125:
			manualResetEvent.WaitOne(300);
		}
		if (taskSerializationData == null)
		{
			return null;
		}
		return new BehaviorSource(taskSerializationData, parentSource);
	}

	private TaskSerializationData LoadTaskSerializationData(byte[] treeBytes)
	{
		TaskSerializationData taskSerializationData = null;
		if (treeBytes != null && treeBytes.Length != 0)
		{
			taskSerializationData = new TaskSerializationData();
			taskSerializationData.MergeFrom(new CodedInputStream(treeBytes));
		}
		return taskSerializationData;
	}

	private static byte[] RawFileSystemLoadBtFile(string path)
	{
		try
		{
			return Singleton<AHLDGDCHIPA>.Instance.KJGJDMKBCJI(path);
		}
		catch (Exception ex)
		{
			Debug.LogError("加载Bt文件失败, exception occured: " + ex.Message);
		}
		return null;
	}

	public void BattleCoreThreadStop(bool block)
	{
		m_ThreadWait = block;
	}

	private byte[] LoadFileFromAsset_MainThread(string path)
	{
		BehaviorSourceAsset behaviorSourceAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<BehaviorSourceAsset>(path);
		if (null == behaviorSourceAsset)
		{
			return null;
		}
		byte[] bytes = behaviorSourceAsset.bytes;
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(behaviorSourceAsset);
		return bytes;
	}
}
