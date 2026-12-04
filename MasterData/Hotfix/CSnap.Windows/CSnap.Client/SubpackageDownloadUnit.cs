using System.Collections.Generic;
using System.Linq;
using Com.CSnapHotfix.Subpackage;
using Sirenix.Utilities;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class SubpackageDownloadUnit : ISubpackageDownloadUnit
{
	private HashSet<string> _tags;

	private Dictionary<string, SubpackageDownloadTask> _currentDownloadTasks;

	private SubpackageDownloadUnitState _state;

	private const int maxDownloadCount = 3;

	private HashSet<string> _downloadedTags;

	private float totalSize;

	private string _unitName;

	public string UnitName => _unitName;

	public SubpackageDownloadUnit(string unitName, List<string> tags)
	{
		_tags = new HashSet<string>();
		_downloadedTags = new HashSet<string>();
		_currentDownloadTasks = new Dictionary<string, SubpackageDownloadTask>();
		_unitName = unitName;
		foreach (string tag in tags)
		{
			HashSet<string> tags2 = new HashSet<string>();
			SubpackageDownloadUnitManager.GetDependents(tag, ref tags2);
			if (tags2 != null && tags2.Count > 0)
			{
				_tags.AddRange(tags2);
			}
			_tags.Add(tag);
		}
		foreach (string tag2 in _tags)
		{
			if (SubpackageService.Instance.CheckSubpackageDownloaded(tag2))
			{
				_downloadedTags.Add(tag2);
			}
		}
		totalSize = 0f;
		foreach (string tag3 in _tags)
		{
			long chunkSize = SubpackageService.Instance.GetChunkSize(tag3);
			totalSize += chunkSize;
		}
		if (_downloadedTags.Count >= _tags.Count)
		{
			_state = SubpackageDownloadUnitState.Done;
		}
	}

	public SubpackageDownloadTask GetSubpackageDownloadTask(string tag)
	{
		if (_currentDownloadTasks.ContainsKey(tag))
		{
			return _currentDownloadTasks.get_Item(tag);
		}
		return null;
	}

	public bool IsContainTag(string tag)
	{
		if (_tags.Contains(tag))
		{
			return true;
		}
		return false;
	}

	public void Start()
	{
		if (_state == SubpackageDownloadUnitState.Done)
		{
			return;
		}
		_state = SubpackageDownloadUnitState.Start;
		foreach (KeyValuePair<string, SubpackageDownloadTask> currentDownloadTask in _currentDownloadTasks)
		{
			SubpackageService.Instance.Start(currentDownloadTask.Value);
		}
	}

	private void _DownLoadAction(bool result, string tag)
	{
		if (_state != SubpackageDownloadUnitState.Done)
		{
			Signals.Get<UpdateDownloadPackageSignal>().Dispatch(tag);
			if (result && !_downloadedTags.Contains(tag))
			{
				_downloadedTags.Add(tag);
				_currentDownloadTasks.Remove(tag);
				Signals.Get<SubpackageTagCompletedSignal>().Dispatch(tag);
			}
			if (_downloadedTags.Count >= _tags.Count)
			{
				_state = SubpackageDownloadUnitState.Done;
				Signals.Get<UpdateAssetsTagDownloadSignal>().Dispatch(UnitName);
				Signals.Get<UpdateDownloadPackageSignal>().Dispatch(UnitName);
				Signals.Get<SubpackageUnitCompletedSignal>().Dispatch(UnitName);
			}
		}
	}

	public void Pause()
	{
		if (_state != SubpackageDownloadUnitState.Start)
		{
			return;
		}
		_state = SubpackageDownloadUnitState.Pause;
		Signals.Get<UpdateAssetsTagDownloadSignal>().Dispatch(UnitName);
		Signals.Get<UpdateDownloadPackageSignal>().Dispatch(UnitName);
		foreach (KeyValuePair<string, SubpackageDownloadTask> currentDownloadTask in _currentDownloadTasks)
		{
			SubpackageService.Instance.Pause(currentDownloadTask.Value);
		}
	}

	public void Dispose()
	{
		_state = SubpackageDownloadUnitState.Delete;
		foreach (KeyValuePair<string, SubpackageDownloadTask> currentDownloadTask in _currentDownloadTasks)
		{
			SubpackageService.Instance.Delete(currentDownloadTask.Value);
		}
		_currentDownloadTasks.Clear();
	}

	public float GetDownloadedSize()
	{
		float num = 0f;
		foreach (string tag in _tags)
		{
			if (SubpackageService.Instance.CheckSubpackageDownloaded(tag))
			{
				num += (float)SubpackageService.Instance.GetChunkSize(tag);
				continue;
			}
			SubpackageDownloadTask subpackageDownloadTask = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadTask(tag);
			if (subpackageDownloadTask != null)
			{
				num += subpackageDownloadTask.GetDownloadedSize();
				continue;
			}
			SubPackageTagStateInfo subpackageChunkDownloadState = SubpackageService.Instance.GetSubpackageChunkDownloadState(tag);
			if (subpackageChunkDownloadState != null)
			{
				num += (float)subpackageChunkDownloadState.DownLoadedNumber;
			}
		}
		return num;
	}

	public float GetTotalSize()
	{
		return totalSize;
	}

	public List<string> GetTags()
	{
		return _tags.ToList();
	}

	public void Update()
	{
		if (_state != SubpackageDownloadUnitState.Start)
		{
			return;
		}
		foreach (KeyValuePair<string, SubpackageDownloadTask> currentDownloadTask in _currentDownloadTasks)
		{
			if (SubpackageService.Instance.CheckSubpackageDownloaded(currentDownloadTask.Value.Tag))
			{
				_DownLoadAction(result: true, currentDownloadTask.Value.Tag);
				break;
			}
		}
		if (_currentDownloadTasks.Count >= 3)
		{
			return;
		}
		foreach (string tag in _tags)
		{
			if (_currentDownloadTasks.ContainsKey(tag))
			{
				continue;
			}
			if (SubpackageService.Instance.CheckSubpackageDownloaded(tag))
			{
				_DownLoadAction(result: true, tag);
				continue;
			}
			Signals.Get<SubpackageTagBeginDownloadSignal>().Dispatch(tag);
			SubpackageDownloadTask subpackageDownloadTask = SubpackageService.Instance.StartDownloadSubpackage(tag, (bool result) =>
			{
				_DownLoadAction(result, tag);
			});
			if (!subpackageDownloadTask.IsDownloaded)
			{
				_currentDownloadTasks.TryAdd(tag, subpackageDownloadTask);
			}
			if (_currentDownloadTasks.Count < 3)
			{
				continue;
			}
			break;
		}
	}

	public SubpackageDownloadUnitState GetSubpackageDownloadUnitState()
	{
		return _state;
	}
}
