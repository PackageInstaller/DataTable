using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using CSnap.Client;
using CSnap.Core;
using Mono.Xml;
using UnityEngine;
using UnityEngine.Networking;

public class AudioManager : IAkObjectUpdater
{
	public delegate void EndOfEventCallback();

	public enum EEntityType
	{
		LocalPlayer,
		Teammate,
		Enemy
	}

	private static AudioManager _instance;

	private GameObject m_WwiseGlobalObject;

	private GameObject m_VoxGlobalObject;

	private AkAudioListener m_listener;

	private GameObject m_VFXGlobalObject;

	private GameObject m_BGMGlobalObject;

	private GameObject m_AMBGlobalObject;

	private Dictionary<string, string> m_BankInfoDict = new Dictionary<string, string>();

	private List<string> m_LoadedBnk = new List<string>();

	private WwiseFilteredAudioManager _WwiseFilteredAudioManager;

	public static bool WwiseEnabled = true;

	private Vector3 m_Position = Vector3.zero;

	public static AudioManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new AudioManager();
			}
			return _instance;
		}
	}

	public GameObject VoxGlobalObject => m_VoxGlobalObject;

	public event Action<Vector3> OnAkObjectUpdateDelegate;

	public void StartUp()
	{
		AkObjectUpdaterProvider.SetUpdater(this);
		m_WwiseGlobalObject = GameObject.Find("wwise_global");
		if (m_WwiseGlobalObject == null)
		{
			m_WwiseGlobalObject = new GameObject("wwise_global");
			m_WwiseGlobalObject.gameObject.SetActive(value: false);
			AkInitializer akInitializer = m_WwiseGlobalObject.AddComponent<AkInitializer>();
			AkWwiseInitializationSettings akWwiseInitializationSettings = Resources.Load<AkWwiseInitializationSettings>("ScriptableObjects/AkWwiseInitializationSettings");
			if (akWwiseInitializationSettings != null)
			{
				Debug.Log("[Audio] Add AkWwiseInitializationSettings");
				akInitializer.InitializationSettings = akWwiseInitializationSettings;
				m_WwiseGlobalObject.gameObject.SetActive(value: true);
				m_WwiseGlobalObject.AddComponent<AkGameObj>();
				_WwiseFilteredAudioManager = m_WwiseGlobalObject.AddComponent<WwiseFilteredAudioManager>();
			}
			UnityEngine.Object.DontDestroyOnLoad(m_WwiseGlobalObject);
			InitXML();
			InitDLCPath();
			InitAkAudioListener();
			InitGlobalAudioEmitter();
		}
	}

	private void InitGlobalAudioEmitter()
	{
		m_VoxGlobalObject = CreateAudioEmitter("WwiseVoxGlobal");
		m_VFXGlobalObject = CreateAudioEmitter("WwiseVFXGlobal");
		m_BGMGlobalObject = CreateAudioEmitter("WwiseBGMGlobal");
		m_AMBGlobalObject = CreateAudioEmitter("WwiseAMBGlobal");
	}

	public void InitDLCPath()
	{
		try
		{
			string soundBankOuterDLCAddr = AudioSetting.GetSoundBankOuterDLCAddr();
			if (!Directory.Exists(soundBankOuterDLCAddr))
			{
				Directory.CreateDirectory(soundBankOuterDLCAddr);
			}
			if (SetDLCPath(soundBankOuterDLCAddr) == AKRESULT.AK_Success)
			{
				Debug.Log("[audio] Wwise Add Base Path success" + soundBankOuterDLCAddr);
			}
			else
			{
				Debug.LogError("[audio] Wwise Add Base Path failed " + soundBankOuterDLCAddr);
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	public void InitAkAudioListener()
	{
		if ((object)Camera.main != null)
		{
			m_listener = Camera.main.gameObject.GetComponent<AkAudioListener>();
			if (m_listener == null)
			{
				m_listener = Camera.main.gameObject.AddComponent<AkAudioListener>();
			}
		}
		else
		{
			Debug.LogError("main camera not exist");
		}
	}

	private AKRESULT SetBasePath(string basePath)
	{
		Debug.Log("==============basePath=================" + basePath);
		return AkUnitySoundEngine.SetBasePath(basePath);
	}

	private AKRESULT SetDLCPath(string dlcPath)
	{
		AKRESULT result = AKRESULT.AK_FileNotFound;
		if (Directory.Exists(dlcPath))
		{
			result = AkUnitySoundEngine.AddBasePath(dlcPath);
		}
		return result;
	}

	public uint PostVFXEvent(string eventName)
	{
		return PostEvent(eventName, m_VFXGlobalObject);
	}

	public uint PostBGMEvent(string eventName)
	{
		return PostEvent(eventName, m_BGMGlobalObject);
	}

	public uint PostAMBEvent(string eventName)
	{
		return PostEvent(eventName, m_AMBGlobalObject);
	}

	public uint PostVOXEvent(string eventName)
	{
		return PostEvent(eventName, m_VoxGlobalObject);
	}

	public uint PostEvent(string eventName, GameObject gameObj)
	{
		if (!TryLoadBank(eventName))
		{
			return 0u;
		}
		uint result = 0u;
		if (!string.IsNullOrEmpty(eventName) && _WwiseFilteredAudioManager.FilteredAudioEvent(eventName) && gameObj != null)
		{
			result = AkUnitySoundEngine.PostEvent(eventName, gameObj);
		}
		return result;
	}

	public uint PostVFXEvent(string eventName, EndOfEventCallback callback)
	{
		return PostEvent(eventName, callback, m_VFXGlobalObject);
	}

	public uint PostBGMEvent(string eventName, EndOfEventCallback callback)
	{
		return PostEvent(eventName, callback, m_BGMGlobalObject);
	}

	public uint PostAMBEvent(string eventName, EndOfEventCallback callback)
	{
		return PostEvent(eventName, callback, m_AMBGlobalObject);
	}

	public uint PostVOXEvent(string eventName, EndOfEventCallback callback)
	{
		return PostEvent(eventName, callback, m_VoxGlobalObject);
	}

	public uint PostEvent(string eventName, EndOfEventCallback callback, GameObject gameObj = null)
	{
		if (!TryLoadBank(eventName))
		{
			return 0u;
		}
		uint result = 0u;
		if (!string.IsNullOrEmpty(eventName))
		{
			result = AkUnitySoundEngine.PostEvent(eventName, gameObj, 1u, EventCallback, callback);
		}
		return result;
	}

	public uint PostVFXSeekEvent(string eventName, float percent)
	{
		return PostSeekEvent(eventName, m_VFXGlobalObject, percent);
	}

	public uint PostBGMSeekEvent(string eventName, float percent)
	{
		return PostSeekEvent(eventName, m_BGMGlobalObject, percent);
	}

	public uint PostAMBSeekEvent(string eventName, float percent)
	{
		return PostSeekEvent(eventName, m_AMBGlobalObject, percent);
	}

	public uint PostVOXSeekEvent(string eventName, float percent)
	{
		return PostSeekEvent(eventName, m_VoxGlobalObject, percent);
	}

	public uint PostSeekEvent(string eventName, GameObject gameObj, float percent)
	{
		if (!TryLoadBank(eventName))
		{
			return 0u;
		}
		uint num = 0u;
		if (!string.IsNullOrEmpty(eventName))
		{
			num = AkUnitySoundEngine.PostEvent(eventName, gameObj);
			AkUnitySoundEngine.SeekOnEvent(eventName, gameObj, percent, in_bSeekToNearestMarker: false, num);
		}
		return num;
	}

	public uint PostSeekEvent(uint playingID, GameObject gameObj, float percent)
	{
		AkUnitySoundEngine.Seek(playingID, percent, in_bSeekToNearestMarker: true);
		return playingID;
	}

	public void StopPlayingID(uint playingId)
	{
		AkUnitySoundEngine.StopPlayingID(playingId);
	}

	public void StopAllSoundOnEmitter(GameObject obj)
	{
		if (obj != null)
		{
			AkUnitySoundEngine.StopAll(obj);
		}
	}

	public bool SetSwitch(string switchGroup, string switchState, GameObject gameObj)
	{
		if (string.IsNullOrEmpty(switchGroup) || string.IsNullOrEmpty(switchState))
		{
			return false;
		}
		return AkUnitySoundEngine.SetSwitch(switchGroup, switchState, gameObj) == AKRESULT.AK_Success;
	}

	public bool SetRTPCValue(string rtpcName, float value)
	{
		return AkUnitySoundEngine.SetRTPCValue(rtpcName, value) == AKRESULT.AK_Success;
	}

	public bool SetState(string stateGroup, string state)
	{
		return AkUnitySoundEngine.SetState(stateGroup, state) == AKRESULT.AK_Success;
	}

	public bool SetRTPCValue(string rtpcName, float value, GameObject ak)
	{
		return AkUnitySoundEngine.SetRTPCValue(rtpcName, value, ak) == AKRESULT.AK_Success;
	}

	public void RequestLoadBankAsync(string bankName)
	{
		if (!string.IsNullOrEmpty(bankName) && !m_LoadedBnk.Contains(bankName))
		{
			AkBankManager.LoadBankAsync(bankName);
			m_LoadedBnk.Add(bankName);
		}
	}

	public void AutoUnLoadBankAsync()
	{
		int count = m_LoadedBnk.Count;
		if (count <= 1)
		{
			return;
		}
		for (int num = count - 1; num >= 0; num--)
		{
			string text = m_LoadedBnk.get_Item(num);
			if (!Enumerable.Contains(AudioSetting.UsualBanks, text))
			{
				UnLoadBank(text);
			}
		}
	}

	public bool TryLoadBank(string eventName)
	{
		if (!WwiseEnabled)
		{
			return false;
		}
		if (string.IsNullOrEmpty(eventName))
		{
			return false;
		}
		if (m_BankInfoDict.TryGetValue(eventName, out var value))
		{
			LoadBank(value);
			return true;
		}
		return false;
	}

	public string TryGetBank(string eventName)
	{
		string value = string.Empty;
		if (!string.IsNullOrEmpty(eventName))
		{
			m_BankInfoDict.TryGetValue(eventName, out value);
		}
		return value;
	}

	public bool LoadBank(string bankName)
	{
		if (!string.IsNullOrEmpty(bankName) && !m_LoadedBnk.Contains(bankName))
		{
			AkBankManager.LoadBank(bankName, decodeBank: false, saveDecodedBank: false);
			m_LoadedBnk.Add(bankName);
			return true;
		}
		return false;
	}

	public void UnLoadBank(string bankName)
	{
		if (!string.IsNullOrEmpty(bankName) && m_LoadedBnk.Contains(bankName))
		{
			AkBankManager.UnloadBank(bankName);
			m_LoadedBnk.Remove(bankName);
		}
	}

	private void EventCallback(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info)
	{
		switch (in_type)
		{
		default:
			_ = 256;
			break;
		case AkCallbackType.AK_EndOfEvent:
			if (in_cookie != null)
			{
				((EndOfEventCallback)in_cookie)();
			}
			break;
		case AkCallbackType.AK_Marker:
			Debug.Log((in_info as AkMarkerCallbackInfo).strLabel);
			break;
		}
	}

	private GameObject CreateAudioEmitter(string name)
	{
		GameObject gameObject = GameObject.Find(name);
		if (gameObject == null)
		{
			gameObject = new GameObject(name);
			gameObject.transform.SetParent(m_WwiseGlobalObject.transform, worldPositionStays: false);
			gameObject.AddComponent<AkGameObj>();
		}
		return gameObject;
	}

	private void InitXML()
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		string path = AudioSetting.GetSoundBankOuterDLCAddr() + "SoundbanksInfo.xml";
		if (File.Exists(path))
		{
			empty = File.ReadAllText(path);
		}
		else
		{
			empty2 = AudioSetting.GetDestinationFolderAddr() + "SoundbanksInfo.xml";
			Debug.Log("===============xmlPath=========" + empty2);
			empty = _ReadBanksInfoInEditor(empty2);
		}
		if (!string.IsNullOrEmpty(empty))
		{
			_ParseBankInfos(empty);
		}
		else
		{
			Debug.LogError("[Audio] xml load failed");
		}
	}

	private IEnumerator LoadDataCoroutine(string path)
	{
		using UnityWebRequest request = UnityWebRequest.Get(path);
		yield return request.SendWebRequest();
		if (request.result == UnityWebRequest.Result.Success)
		{
			if (request.downloadHandler.data.Length == 0)
			{
				Debug.LogError("[Audio] read failed: " + path);
			}
			else
			{
				Debug.Log("[Audio] read success: " + path);
			}
		}
		else
		{
			Debug.LogError("[Audio] LoadFile failed: " + path);
		}
	}

	private string _ReadBanksInfoInEditor(string path)
	{
		using UnityWebRequest unityWebRequest = UnityWebRequest.Get(path);
		UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = unityWebRequest.SendWebRequest();
		while (!unityWebRequestAsyncOperation.isDone)
		{
		}
		if (unityWebRequest.result != UnityWebRequest.Result.Success)
		{
			return string.Empty;
		}
		return unityWebRequest.downloadHandler.text;
	}

	private void _ParseBankInfos(string text)
	{
		m_BankInfoDict.Clear();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		SecurityParser securityParser = new SecurityParser();
		securityParser.LoadXml(text);
		foreach (SecurityElement child in securityParser.ToXml().SearchForChildByTag("SoundBanks").Children)
		{
			if (!(child.Tag == "SoundBank"))
			{
				continue;
			}
			string value = string.Empty;
			for (int i = 0; i < child.Children.Count; i++)
			{
				SecurityElement securityElement2 = child.Children.get_Item(i) as SecurityElement;
				if (securityElement2.Tag == "ShortName")
				{
					value = securityElement2.Text;
				}
				if (!(securityElement2.Tag == "Events") || string.IsNullOrWhiteSpace(value))
				{
					continue;
				}
				string empty = string.Empty;
				foreach (SecurityElement child2 in securityElement2.Children)
				{
					empty = child2.Attribute("Name");
					if (!m_BankInfoDict.ContainsKey(empty))
					{
						m_BankInfoDict.Add(empty, value);
					}
				}
			}
		}
	}

	public void GetLoadedBnk(ref List<string> result)
	{
		result.AddRange(m_LoadedBnk);
	}

	public void RegisterForUpdates(Action<Vector3> updateAction)
	{
		OnAkObjectUpdateDelegate += updateAction;
	}

	public void UnregisterFromUpdates(Action<Vector3> updateAction)
	{
		OnAkObjectUpdateDelegate -= updateAction;
	}

	public void MonoUpdate(float deltaTime)
	{
		if (m_listener != null)
		{
			m_Position = m_listener.transform.position;
			if (OnAkObjectUpdateDelegate != null)
			{
				OnAkObjectUpdateDelegate(m_Position);
			}
		}
	}

	public void PostPawnMoveEvent(World world, GameObject soundSource, Collider groundCollider, int soundEffectIndex, EEntityType entityType)
	{
		AddFootSwitch(soundSource, groundCollider);
		string moveSound = AudioSetting.GetMoveSound(world, soundEffectIndex, entityType);
		PostEvent(moveSound, soundSource);
	}

	private void AddFootSwitch(GameObject audioEmitter, Collider groundCollider)
	{
		string moveMaterial = GetMoveMaterial(audioEmitter, groundCollider, AudioSetting.offset, AudioSetting.dir);
		if (!string.IsNullOrEmpty(moveMaterial))
		{
			SetSwitch(AudioSetting.moveSwitchGroup, moveMaterial, audioEmitter);
		}
	}

	public string GetMoveMaterial(GameObject go, Vector3 offset, Vector3 dir)
	{
		if (go == null)
		{
			return "";
		}
		if (Physics.Raycast(go.transform.position + offset, dir, out var hitInfo, LayerMask.NameToLayer("GamePlay/Layer_StaticActor")) && (bool)hitInfo.collider.gameObject)
		{
			Collider component = hitInfo.collider.gameObject.GetComponent<Collider>();
			if ((bool)component && (bool)component.material)
			{
				return GetColliderPhysicalMaterialName((int)component.sharedMaterial.dynamicFriction);
			}
		}
		return "";
	}

	public string GetMoveMaterial(GameObject go, Collider groundCollider, Vector3 offset, Vector3 dir)
	{
		if (go == null)
		{
			return "";
		}
		if (groundCollider == null)
		{
			return GetMoveMaterial(go, offset, dir);
		}
		if ((bool)groundCollider.material)
		{
			return GetColliderPhysicalMaterialName((int)groundCollider.sharedMaterial.dynamicFriction);
		}
		return "";
	}

	public string GetColliderPhysicalMaterialName(int key)
	{
		if (PbConfigManager.GetTables().TBPhysicMaterialConfig.DataMap.TryGetValue(key, out var value))
		{
			return value.Name;
		}
		return AudioSetting.defaultMoveMaterial;
	}
}
