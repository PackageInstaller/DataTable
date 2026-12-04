using System.Collections.Generic;

namespace CSnap.Client;

public class SubpackageProgressViewManager
{
	private List<MonoSubpackageProgress> _progresses = new List<MonoSubpackageProgress>();

	private static SubpackageProgressViewManager _instance;

	public static SubpackageProgressViewManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SubpackageProgressViewManager();
				Signals.Get<UpdateAssetsTagDownloadSignal>().AddListener(_instance.OnUpdateAssetsTagDownloadSignal);
			}
			return _instance;
		}
	}

	public void Register(MonoSubpackageProgress progress)
	{
		if (!_progresses.Contains(progress))
		{
			_progresses.Add(progress);
		}
	}

	public void Remove(MonoSubpackageProgress progress)
	{
		if (_progresses.Contains(progress))
		{
			_progresses.Remove(progress);
		}
	}

	public void DownLoadTag(string tag)
	{
		if (AssetBundleManager.IsUseSubpackage() && _progresses != null)
		{
			for (int i = 0; i < _progresses.Count; i++)
			{
				_progresses.get_Item(i).SetActive(isActive: false);
			}
			for (int j = 0; j < _progresses.Count; j++)
			{
				_progresses.get_Item(j).ChangeDownloadTag(tag);
			}
		}
	}

	private void OnUpdateAssetsTagDownloadSignal(string tagName)
	{
		for (int i = 0; i < _progresses.Count; i++)
		{
			MonoSubpackageProgress monoSubpackageProgress = _progresses.get_Item(i);
			if ((object)monoSubpackageProgress != null && monoSubpackageProgress.HasTag(tagName))
			{
				_progresses.get_Item(i).UpdateProgressUI();
			}
		}
	}
}
