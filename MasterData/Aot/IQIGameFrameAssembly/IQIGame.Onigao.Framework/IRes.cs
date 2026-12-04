using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public interface IRes : IRefCounter, IEnumeratorTask, IReusableClass, IAsyncTask
{
	string AssetName { get; }

	ResState State { get; }

	ResType ResType { get; }

	UnityEngine.Object Asset { get; }

	float Progress { get; }

	void InitAssetType(Type resType);

	bool Load();

	void LoadAsync();

	List<IRes> GetAndRetainDependResList();

	bool ReleaseRes();

	void Put2Pool();
}
