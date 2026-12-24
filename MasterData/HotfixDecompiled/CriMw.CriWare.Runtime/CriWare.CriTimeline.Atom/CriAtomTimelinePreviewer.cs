namespace CriWare.CriTimeline.Atom
{
	public class CriAtomTimelinePreviewer : IDisposable
	{
		private class PlayerSource : IDisposable
		{
			public readonly CriAtomExPlayer player;

			public readonly CriAtomEx3dSource source3d;

			private Vector3? lastPos;

			private bool disposed;

			public PlayerSource()
			{
				player = new CriAtomExPlayer();
				source3d = new CriAtomEx3dSource();
				lastPos = null;
				player.Set3dSource(source3d);
				player.UpdateAll();
			}

			~PlayerSource()
			{
				dispose();
			}

			public void Dispose()
			{
				dispose();
				GC.SuppressFinalize(this);
			}

			private void dispose()
			{
				if (!disposed)
				{
					player.Dispose();
					source3d.Dispose();
				}
				disposed = true;
			}

			public void Set3dTransform(Vector3 pos, Vector3 forward, Vector3 up, float deltaTime)
			{
				source3d.SetPosition(pos.x, pos.y, pos.z);
				if (!lastPos.HasValue)
				{
					lastPos = pos;
				}
				else if (deltaTime > 0f)
				{
					Vector3 vector = (pos - lastPos.Value) / deltaTime;
					source3d.SetVelocity(vector.x, vector.y, vector.z);
					lastPos = pos;
				}
				source3d.SetOrientation(forward, up);
				source3d.Update();
			}

			public void ClearLastPos()
			{
				lastPos = null;
			}
		}

		private class PreviewListener : IDisposable
		{
			public readonly CriAtomEx3dListener listener;

			public readonly CriAtomListener transformObj;

			private Vector3? lastPos;

			private bool disposed;

			public PreviewListener(CriAtomListener listenerObj)
			{
				listener = new CriAtomEx3dListener();
				transformObj = listenerObj;
				lastPos = null;
			}

			~PreviewListener()
			{
				dispose();
			}

			public void Dispose()
			{
				dispose();
				GC.SuppressFinalize(this);
			}

			private void dispose()
			{
				if (!disposed)
				{
					listener.Dispose();
				}
				disposed = true;
			}

			public void Set3dTransform(float deltaTime)
			{
				if (listener != null && !(transformObj == null))
				{
					Transform transform = transformObj.transform;
					listener.SetPosition(transform.position.x, transform.position.y, transform.position.z);
					if (!lastPos.HasValue)
					{
						lastPos = transform.position;
					}
					else if (deltaTime > 0f)
					{
						Vector3 vector = (transform.position - lastPos.Value) / deltaTime;
						listener.SetVelocity(vector.x, vector.y, vector.z);
						lastPos = transform.position;
					}
					listener.SetOrientation(transform.forward.x, transform.forward.y, transform.forward.z, transform.up.x, transform.up.y, transform.up.z);
					listener.Update();
				}
			}

			public void Exile()
			{
				listener.SetPosition(float.MaxValue, float.MaxValue, float.MaxValue);
				listener.Update();
			}

			public void ClearLastPos()
			{
				lastPos = null;
			}
		}

		private static CriAtomTimelinePreviewer instance;

		private CriAtom atom;

		private string lastAcfFile = "";

		private Dictionary<string, CriAtomExAcb> acbTable;

		private Dictionary<Guid, PlayerSource> playerTable;

		private Dictionary<Guid, PreviewListener> listenerTable;

		private List<KeyValuePair<Guid, PreviewListener>> listenerPurgeList;

		private Guid? trackIdForListenerUpdate;

		public static CriAtomTimelinePreviewer Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new CriAtomTimelinePreviewer();
				}
				return instance;
			}
		}

		public static bool IsInitialized
		{
			get
			{
				if (instance == null)
				{
					return false;
				}
				return true;
			}
		}

		public static void InstanceDispose()
		{
			if (instance != null)
			{
				instance.Dispose();
				instance = null;
			}
		}

		public CriAtomTimelinePreviewer()
		{
			acbTable = new Dictionary<string, CriAtomExAcb>();
			playerTable = new Dictionary<Guid, PlayerSource>();
			listenerTable = new Dictionary<Guid, PreviewListener>();
			listenerPurgeList = new List<KeyValuePair<Guid, PreviewListener>>();
		}

		private PlayerSource GetPlayer(Guid trackId)
		{
			if (playerTable.ContainsKey(trackId))
			{
				return playerTable[trackId];
			}
			PlayerSource playerSource = new PlayerSource();
			try
			{
				playerTable.Add(trackId, playerSource);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[CRIWARE] Timeline Previewer: Failed adding preview player (" + ex.Message + ")");
			}
			return playerSource;
		}

		public void Update3dTransform(Guid trackId, Transform transform, float deltaTime)
		{
			GetPlayer(trackId).Set3dTransform(transform.position, transform.forward, transform.up, deltaTime);
		}

		public void InitPreviewListenerList(CriAtomListener[] listenerList)
		{
			foreach (PreviewListener value in listenerTable.Values)
			{
				value.Dispose();
			}
			listenerTable.Clear();
			if (listenerList == null || listenerList.Length == 0)
			{
				return;
			}
			CriAtomListener.DummyNativeListener?.SetPosition(float.MaxValue, float.MaxValue, float.MaxValue);
			CriAtomListener.DummyNativeListener?.Update();
			for (int i = 0; i < listenerList.Length; i++)
			{
				if (!listenerTable.ContainsKey(listenerList[i].guid))
				{
					listenerTable.Add(listenerList[i].guid, new PreviewListener(listenerList[i]));
				}
			}
		}

		public void UpdateAllListeners(Guid trackId, float deltaTime, CriAtomListener exclusiveObj)
		{
			if (!trackIdForListenerUpdate.HasValue)
			{
				trackIdForListenerUpdate = trackId;
			}
			else if (trackIdForListenerUpdate != trackId)
			{
				return;
			}
			if (exclusiveObj != null && !listenerTable.ContainsKey(exclusiveObj.guid))
			{
				listenerTable.Add(exclusiveObj.guid, new PreviewListener(exclusiveObj));
			}
			listenerPurgeList.Clear();
			foreach (KeyValuePair<Guid, PreviewListener> item in listenerTable)
			{
				if (item.Value.transformObj == null)
				{
					listenerPurgeList.Add(item);
				}
				else if (exclusiveObj != null)
				{
					if (item.Key == exclusiveObj.guid)
					{
						item.Value.Set3dTransform(deltaTime);
					}
					else
					{
						item.Value.Exile();
					}
				}
				else
				{
					item.Value.Set3dTransform(deltaTime);
				}
			}
			foreach (KeyValuePair<Guid, PreviewListener> listenerPurge in listenerPurgeList)
			{
				listenerPurge.Value.Dispose();
				listenerTable.Remove(listenerPurge.Key);
			}
			if (listenerTable.Count <= 0)
			{
				CriAtomListener.DummyNativeListener?.SetPosition(0f, 0f, 0f);
				CriAtomListener.DummyNativeListener?.Update();
			}
			else
			{
				CriAtomListener.DummyNativeListener?.SetPosition(float.MaxValue, float.MaxValue, float.MaxValue);
				CriAtomListener.DummyNativeListener?.Update();
			}
		}

		public void SetCue(Guid trackId, CriAtomExAcb acb, string cueName)
		{
			if (acb != null && !string.IsNullOrEmpty(cueName))
			{
				GetPlayer(trackId).player.SetCue(acb, cueName);
			}
			else
			{
				UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: insufficient ACB or cue name");
			}
		}

		public CriAtomExAcb GetAcb(string acbPath, string awbPath)
		{
			if (string.IsNullOrEmpty(acbPath))
			{
				UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: cuesheet path is vacant");
				return null;
			}
			atom = UnityEngine.Object.FindObjectOfType<CriAtom>();
			if (atom != null && lastAcfFile != atom.acfFile)
			{
				CriAtomEx.UnregisterAcf();
				CriAtomEx.RegisterAcf(null, Path.Combine(Common.streamingAssetsPath, atom.acfFile));
				lastAcfFile = atom.acfFile;
			}
			if (acbTable.ContainsKey(acbPath))
			{
				return acbTable[acbPath];
			}
			CriAtomExAcb criAtomExAcb = CriAtomExAcb.LoadAcbFile(null, acbPath, awbPath);
			if (criAtomExAcb != null)
			{
				try
				{
					acbTable.Add(acbPath, criAtomExAcb);
				}
				catch (Exception ex)
				{
					if (ex is ArgumentException)
					{
						UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: ACB already existing.");
					}
					else
					{
						UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: ACB Dictionary exception: " + ex.Message);
					}
				}
			}
			else
			{
				UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: Failed loading ACB/AWB file.");
			}
			return criAtomExAcb;
		}

		public CriAtomExPlayback Play(Guid trackId)
		{
			PlayerSource player = GetPlayer(trackId);
			player.ClearLastPos();
			return player.player.Start();
		}

		public void StopTrack(Guid trackId, bool stopWithoutRelease = true)
		{
			if (stopWithoutRelease)
			{
				GetPlayer(trackId).player.StopWithoutReleaseTime();
			}
			else
			{
				GetPlayer(trackId).player.Stop();
			}
		}

		public void StopAllTracks(bool stopWithoutRelease = true)
		{
			foreach (KeyValuePair<Guid, PlayerSource> item in playerTable)
			{
				if (stopWithoutRelease)
				{
					item.Value.player.StopWithoutReleaseTime();
				}
				else
				{
					item.Value.player.Stop();
				}
			}
		}

		public void SetStartTime(Guid trackId, long startTimeMs)
		{
			GetPlayer(trackId).player.SetStartTime(startTimeMs);
		}

		public void SetLoop(Guid trackId, bool sw)
		{
			GetPlayer(trackId).player.Loop(sw);
		}

		public void SetVolume(Guid trackId, float volume)
		{
			GetPlayer(trackId).player.SetVolume(volume);
		}

		public void SetPitch(Guid trackId, float pitch)
		{
			GetPlayer(trackId).player.SetPitch(pitch);
		}

		public void SetAISAC(Guid trackId, string controlName, float value)
		{
			GetPlayer(trackId).player.SetAisacControl(controlName, value);
		}

		public void PlayerUpdateParameter(Guid trackId, CriAtomExPlayback atomExPlayback)
		{
			GetPlayer(trackId).player.Update(atomExPlayback);
		}

		public void UpdateTimelineExtension(CriAtomSourceBase bindObject, Guid trackGuid)
		{
			_ = GetPlayer(trackGuid).player;
		}

		~CriAtomTimelinePreviewer()
		{
			Dispose(disposing: false);
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			foreach (PlayerSource value in playerTable.Values)
			{
				value.Dispose();
			}
			playerTable.Clear();
			foreach (CriAtomExAcb value2 in acbTable.Values)
			{
				value2.Dispose();
			}
			acbTable.Clear();
			foreach (PreviewListener value3 in listenerTable.Values)
			{
				value3.Dispose();
			}
			listenerTable.Clear();
			listenerPurgeList.Clear();
		}
	}
}
