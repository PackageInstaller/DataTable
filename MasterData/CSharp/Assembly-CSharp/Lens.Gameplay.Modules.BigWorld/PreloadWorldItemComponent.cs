using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadWorldItemComponent : PreloadComponent
{
	public WorldInstanceCreationData debugData;

	public IEnumerator preloadFunc;

	private Action<int, CancellationToken> m_OnComplete;

	private Action<int> m_OnCancel;

	private TDWorldItem m_WorldItem;

	private bool m_WaitSkills;

	private PreloadSkillComponent m_PreloadSkillComponent;

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadWorldItemComponent";

	protected override EntityPreloadManager.EFrameActionTaskGroup frameActionTaskGroup => EntityPreloadManager.EFrameActionTaskGroup.createEntity;

	protected override int frameActionTaskWeight => 1;

	private string path { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		if (m_PreloadSkillComponent != null)
		{
			ClassManager.Free(m_PreloadSkillComponent);
			m_PreloadSkillComponent = null;
		}
		m_OnComplete = null;
		m_OnCancel = null;
		path = null;
	}

	public async UniTask PreloadWorldItem(int entityId, TDWorldItem itemResource, Action<int> onCancel, CancellationToken token)
	{
		EntityID = entityId;
		m_OnCancel = onCancel;
		m_WaitSkills = false;
		m_WorldItem = itemResource;
		Dictionary<int, int> skillList = itemResource.GetSkillList();
		if (itemResource.GetSkillList().Count > 0)
		{
			m_WaitSkills = true;
			m_PreloadSkillComponent = ClassManager.Get<PreloadSkillComponent>();
			m_PreloadSkillComponent.InitPriority(EEntityType.WorldItem, isMainControl: true);
			m_PreloadSkillComponent.PreloadSkills(skillList.Values.ToList(), entityId, preloadSkillAnimation: false, 0L, OnLoadedEnd);
		}
		await RunOfUniTask(itemResource, token);
	}

	private async UniTask RunOfUniTask(TDWorldItem itemResource, CancellationToken token)
	{
		await EPreloadWorldItem(itemResource, token);
	}

	private void OnLoadedEnd()
	{
		m_WaitSkills = false;
	}

	private async UniTask EPreloadWorldItem(TDWorldItem itemResource, CancellationToken? _token = null)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		int waitCount = 0;
		token.ThrowIfCancellationRequested();
		while (m_WaitSkills)
		{
			await UniTask.WaitUntil(() =>
			{
				waitCount++;
				return waitCount > 120 || !m_WaitSkills;
			}, PlayerLoopTiming.Update, token);
		}
		try
		{
			path = ((null != itemResource) ? itemResource.GetResourcePath() : string.Empty);
			PreloadModel(path);
			await Build(null, token);
			OnCreateEnd(token);
		}
		catch (OperationCanceledException)
		{
			m_OnCancel?.Invoke(EntityID);
			throw;
		}
		catch (Exception ex2)
		{
			LogManager.LogError($"Item [{EntityID}] 预加载失败，错误原因见下条");
			MJLog.LogError(ex2.ToString());
		}
	}

	private void OnCreateEnd(CancellationToken token)
	{
		m_OnComplete?.Invoke(EntityID, token);
	}
}
