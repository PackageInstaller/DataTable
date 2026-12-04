using System;
using System.Collections.Generic;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

internal sealed class HomeLandWallAttachmentManager
{
	private sealed class AttachmentPlan
	{
		public readonly int DecorationEntityId;

		public readonly HomeLandWallAttachmentRequest Request;

		public readonly List<HomeLandWallSurfaceCellKey> Cells;

		public AttachmentPlan(int decorationEntityId, HomeLandWallAttachmentRequest request, List<HomeLandWallSurfaceCellKey> cells)
		{
			DecorationEntityId = decorationEntityId;
			Request = request;
			Cells = cells;
		}
	}

	private readonly HomeLandWallSurfaceIndex _surfaceIndex;

	private readonly Dictionary<int, HomeLandWallAttachmentRuntime> _attachments = new Dictionary<int, HomeLandWallAttachmentRuntime>();

	private readonly Dictionary<HomeLandWallSurfaceCellKey, int> _surfaceOccupancy = new Dictionary<HomeLandWallSurfaceCellKey, int>();

	private readonly Dictionary<HomeLandWallSurfaceCellKey, int> _batchValidationOccupancy = new Dictionary<HomeLandWallSurfaceCellKey, int>();

	private readonly Dictionary<int, AttachmentPlan> _batchPlans = new Dictionary<int, AttachmentPlan>();

	private readonly List<int> _batchDecorationIds = new List<int>();

	public HomeLandWallAttachmentManager(HomeLandWallSurfaceIndex surfaceIndex)
	{
		_surfaceIndex = surfaceIndex;
	}

	public bool TryAttach(int decorationEntityId, HomeLandWallAttachmentRequest request, out string error)
	{
		if (!TryBuildPlan(decorationEntityId, request, out var plan, out error) || !CanReservePlan(plan, null, out error))
		{
			return false;
		}
		CommitPlan(plan);
		error = null;
		return true;
	}

	public bool TryRestoreAttachment(int decorationEntityId, HomeLandWallAttachmentRequest request, out string error)
	{
		if (TryAttach(decorationEntityId, request, out error))
		{
			return true;
		}
		if (_attachments.TryGetValue(decorationEntityId, out var value))
		{
			RemoveAttachmentOccupancy(value);
			value.Request = request;
		}
		else if (decorationEntityId > 0)
		{
			value = new HomeLandWallAttachmentRuntime(decorationEntityId, request);
			_attachments.Add(decorationEntityId, value);
		}
		if (value != null)
		{
			value.IsValid = false;
			value.OccupiedCells.Clear();
		}
		return false;
	}

	public bool CanAttach(int decorationEntityId, HomeLandWallAttachmentRequest request, out string error)
	{
		if (decorationEntityId <= 0)
		{
			error = "Decoration entity id must be greater than zero.";
			return false;
		}
		if (!TryValidateRequest(request, out var sourceSpan, out error))
		{
			return false;
		}
		List<HomeLandWallSurfaceCellKey> list = ListPool<HomeLandWallSurfaceCellKey>.Get();
		try
		{
			return TryResolveSurfaceRange(request, sourceSpan, list, out error) && CanReserveCells(decorationEntityId, list, null, out error);
		}
		finally
		{
			ListPool<HomeLandWallSurfaceCellKey>.Put(list);
		}
	}

	public bool CanPlaceOnSurface(HomeLandWallAttachmentRequest request, out string error)
	{
		if (TryValidateRequest(request, out var sourceSpan, out error))
		{
			return TryResolveSurfaceRange(request, sourceSpan, null, out error);
		}
		return false;
	}

	public bool CanAttachBatch(IReadOnlyDictionary<int, HomeLandWallAttachmentRequest> requests, out string error)
	{
		return TryBuildBatchPlans(requests, out error);
	}

	public bool TryAttachBatch(IReadOnlyDictionary<int, HomeLandWallAttachmentRequest> requests, out string error)
	{
		if (!TryBuildBatchPlans(requests, out error))
		{
			return false;
		}
		foreach (int batchDecorationId in _batchDecorationIds)
		{
			if (_attachments.TryGetValue(batchDecorationId, out var value))
			{
				RemoveAttachmentOccupancy(value);
			}
		}
		foreach (int batchDecorationId2 in _batchDecorationIds)
		{
			CommitPlan(_batchPlans.get_Item(batchDecorationId2));
		}
		error = null;
		return true;
	}

	public bool TryCollectAttachmentSpanIds(HomeLandWallAttachmentRequest request, ISet<HomeLandWallSpanId> spanIds)
	{
		if (spanIds == null)
		{
			return false;
		}
		spanIds.Clear();
		if (!TryValidateRequest(request, out var sourceSpan, out var error) || !TryResolveSurfaceRange(request, sourceSpan, null, out error, spanIds))
		{
			spanIds.Clear();
			return false;
		}
		return spanIds.Count > 0;
	}

	public bool Detach(int decorationEntityId)
	{
		if (!_attachments.TryGetValue(decorationEntityId, out var value))
		{
			return false;
		}
		RemoveAttachmentOccupancy(value);
		_attachments.Remove(decorationEntityId);
		return true;
	}

	public bool TryGetAttachment(int decorationEntityId, out HomeLandWallAttachmentRuntime attachment)
	{
		return _attachments.TryGetValue(decorationEntityId, out attachment);
	}

	public List<int> RebuildOccupancy(out List<int> revalidatedDecorations)
	{
		_surfaceOccupancy.Clear();
		List<int> list = new List<int>();
		revalidatedDecorations = new List<int>();
		List<int> list2 = new List<int>(_attachments.Keys);
		list2.Sort();
		foreach (int item in list2)
		{
			HomeLandWallAttachmentRuntime homeLandWallAttachmentRuntime = _attachments.get_Item(item);
			bool isValid = homeLandWallAttachmentRuntime.IsValid;
			homeLandWallAttachmentRuntime.OccupiedCells.Clear();
			if (TryBuildPlan(item, homeLandWallAttachmentRuntime.Request, out var plan, out var error) && CanReservePlan(plan, null, out error))
			{
				ReservePlan(homeLandWallAttachmentRuntime, plan);
				if (!isValid)
				{
					revalidatedDecorations.Add(item);
				}
			}
			else
			{
				homeLandWallAttachmentRuntime.IsValid = false;
				if (isValid)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public List<int> Clear()
	{
		List<int> list = new List<int>();
		foreach (HomeLandWallAttachmentRuntime value in _attachments.Values)
		{
			if (value.IsValid)
			{
				list.Add(value.DecorationEntityId);
			}
			value.IsValid = false;
			value.OccupiedCells.Clear();
		}
		_surfaceOccupancy.Clear();
		_attachments.Clear();
		return list;
	}

	private bool TryBuildBatchPlans(IReadOnlyDictionary<int, HomeLandWallAttachmentRequest> requests, out string error)
	{
		_batchPlans.Clear();
		_batchValidationOccupancy.Clear();
		_batchDecorationIds.Clear();
		if (requests == null || requests.Count == 0)
		{
			error = null;
			return true;
		}
		foreach (int key in requests.Keys)
		{
			_batchDecorationIds.Add(key);
		}
		_batchDecorationIds.Sort();
		foreach (int batchDecorationId in _batchDecorationIds)
		{
			if (!TryBuildPlan(batchDecorationId, requests.get_Item(batchDecorationId), out var plan, out error) || !CanReservePlan(plan, requests, out error))
			{
				return false;
			}
			foreach (HomeLandWallSurfaceCellKey cell in plan.Cells)
			{
				if (_batchValidationOccupancy.TryGetValue(cell, out var value) && value != batchDecorationId)
				{
					error = $"Wall surface cell ({cell.U},{cell.V}, layer {cell.Layer}) is occupied by selected decoration {value}.";
					return false;
				}
				_batchValidationOccupancy.set_Item(cell, batchDecorationId);
			}
			_batchPlans.Add(batchDecorationId, plan);
		}
		error = null;
		return true;
	}

	private bool TryBuildPlan(int decorationEntityId, HomeLandWallAttachmentRequest request, out AttachmentPlan plan, out string error)
	{
		plan = null;
		if (decorationEntityId <= 0)
		{
			error = "Decoration entity id must be greater than zero.";
			return false;
		}
		if (!TryValidateRequest(request, out var sourceSpan, out error))
		{
			return false;
		}
		int num = 2;
		int num2 = ((request.OccupiedSides != HomeLandWallSurfaceSide.Both) ? 1 : 2);
		List<HomeLandWallSurfaceCellKey> cells = new List<HomeLandWallSurfaceCellKey>(request.Size.x * request.Size.y * num * num * num2);
		if (!TryResolveSurfaceRange(request, sourceSpan, cells, out error))
		{
			return false;
		}
		plan = new AttachmentPlan(decorationEntityId, request, cells);
		error = null;
		return true;
	}

	private bool TryValidateRequest(HomeLandWallAttachmentRequest request, out HomeLandVirtualWallSpan sourceSpan, out string error)
	{
		if (!_surfaceIndex.TryGetActiveSpan(request.SpanId, out sourceSpan))
		{
			error = $"Wall span {request.SpanId} is not active.";
			return false;
		}
		if (request.Floor > 0 && request.Floor != sourceSpan.Floor)
		{
			error = $"Attachment floor {request.Floor} does not match wall span floor {sourceSpan.Floor}.";
			return false;
		}
		if (request.Side != HomeLandWallSurfaceSide.Front && request.Side != HomeLandWallSurfaceSide.Back)
		{
			error = "Attachment side must be Front or Back.";
			return false;
		}
		if ((request.OccupiedSides != HomeLandWallSurfaceSide.Front && request.OccupiedSides != HomeLandWallSurfaceSide.Back && request.OccupiedSides != HomeLandWallSurfaceSide.Both) || (request.OccupiedSides & request.Side) == 0)
		{
			error = "Attachment occupied sides must contain its presentation side.";
			return false;
		}
		if (request.Size.x <= 0 || request.Size.y <= 0 || request.OffsetV < 0)
		{
			error = "Attachment size and vertical offset must be valid.";
			return false;
		}
		if (request.Layer < 0 || request.Layer >= 3)
		{
			error = $"Wall occupancy layer {request.Layer} is out of range.";
			return false;
		}
		error = null;
		return true;
	}

	private bool TryResolveSurfaceRange(HomeLandWallAttachmentRequest request, HomeLandVirtualWallSpan sourceSpan, List<HomeLandWallSurfaceCellKey> cells, out string error, ISet<HomeLandWallSpanId> spanIds = null)
	{
		int num = 2;
		Vector2Int vector2Int = sourceSpan.End2 - sourceSpan.Start2;
		Vector2Int vector2Int2 = new Vector2Int(Math.Sign(vector2Int.x), Math.Sign(vector2Int.y));
		Vector2Int gridOrigin = HomeLandVirtualWallMounting.GetGridOrigin2(sourceSpan);
		Vector2Int vector2Int3 = gridOrigin + vector2Int2 * (request.OffsetU * num);
		Vector2Int end = vector2Int3 + vector2Int2 * (request.Size.x * num);
		if (_surfaceIndex.IsAttachmentBlockedByCrossingWall(sourceSpan, request, vector2Int3, end))
		{
			error = "Attachment rectangle crosses a wall junction on its occupied side.";
			return false;
		}
		for (int i = 0; i < request.Size.x; i++)
		{
			Vector2Int vector2Int4 = gridOrigin + vector2Int2 * ((request.OffsetU + i) * num);
			for (int j = 0; j < num; j++)
			{
				Vector2Int vector2Int5 = vector2Int4 + vector2Int2 * j;
				Vector2Int edgeEnd = vector2Int5 + vector2Int2;
				HomeLandWallUnitEdgeKey edgeKey = HomeLandWallSurfaceIndex.CreateUnitEdgeKey(sourceSpan, vector2Int5, edgeEnd);
				if (!_surfaceIndex.TryGetCanonicalSurfaceCellSpan(sourceSpan, request, edgeKey, out var cellSpan))
				{
					error = "Attachment rectangle crosses a disconnected or incompatible wall surface.";
					return false;
				}
				spanIds?.Add(cellSpan.Id);
				if (cells == null)
				{
					continue;
				}
				int spanCellOffset = HomeLandWallSurfaceIndex.GetSpanCellOffset(cellSpan, edgeKey);
				for (int k = 0; k < request.Size.y; k++)
				{
					int num2 = (request.OffsetV + k) * num;
					for (int l = 0; l < num; l++)
					{
						AddOccupiedSideCells(cells, request.OccupiedSides, cellSpan.Id, spanCellOffset, num2 + l, request.Layer);
					}
				}
			}
		}
		error = null;
		return true;
	}

	private bool CanReservePlan(AttachmentPlan plan, IReadOnlyDictionary<int, HomeLandWallAttachmentRequest> batchRequests, out string error)
	{
		return CanReserveCells(plan.DecorationEntityId, plan.Cells, batchRequests, out error);
	}

	private bool CanReserveCells(int decorationEntityId, List<HomeLandWallSurfaceCellKey> cells, IReadOnlyDictionary<int, HomeLandWallAttachmentRequest> batchRequests, out string error)
	{
		foreach (HomeLandWallSurfaceCellKey cell in cells)
		{
			if (_surfaceOccupancy.TryGetValue(cell, out var value) && value != decorationEntityId && (batchRequests == null || !batchRequests.ContainsKey(value)))
			{
				error = $"Wall surface cell ({cell.U},{cell.V}, layer {cell.Layer}) is occupied by decoration {value}.";
				return false;
			}
		}
		error = null;
		return true;
	}

	private void CommitPlan(AttachmentPlan plan)
	{
		if (!_attachments.TryGetValue(plan.DecorationEntityId, out var value))
		{
			value = new HomeLandWallAttachmentRuntime(plan.DecorationEntityId, plan.Request);
			_attachments.Add(plan.DecorationEntityId, value);
		}
		else
		{
			RemoveAttachmentOccupancy(value);
			value.Request = plan.Request;
		}
		ReservePlan(value, plan);
	}

	private void ReservePlan(HomeLandWallAttachmentRuntime attachment, AttachmentPlan plan)
	{
		attachment.OccupiedCells.Clear();
		attachment.OccupiedCells.AddRange(plan.Cells);
		foreach (HomeLandWallSurfaceCellKey occupiedCell in attachment.OccupiedCells)
		{
			_surfaceOccupancy.set_Item(occupiedCell, attachment.DecorationEntityId);
		}
		attachment.IsValid = true;
	}

	private void RemoveAttachmentOccupancy(HomeLandWallAttachmentRuntime attachment)
	{
		foreach (HomeLandWallSurfaceCellKey occupiedCell in attachment.OccupiedCells)
		{
			if (_surfaceOccupancy.TryGetValue(occupiedCell, out var value) && value == attachment.DecorationEntityId)
			{
				_surfaceOccupancy.Remove(occupiedCell);
			}
		}
		attachment.OccupiedCells.Clear();
		attachment.IsValid = false;
	}

	private static void AddOccupiedSideCells(List<HomeLandWallSurfaceCellKey> cells, HomeLandWallSurfaceSide occupiedSides, HomeLandWallSpanId spanId, int u, int v, int layer)
	{
		if ((occupiedSides & HomeLandWallSurfaceSide.Front) != 0)
		{
			cells.Add(new HomeLandWallSurfaceCellKey(spanId, HomeLandWallSurfaceSide.Front, u, v, layer));
		}
		if ((occupiedSides & HomeLandWallSurfaceSide.Back) != 0)
		{
			cells.Add(new HomeLandWallSurfaceCellKey(spanId, HomeLandWallSurfaceSide.Back, u, v, layer));
		}
	}
}
