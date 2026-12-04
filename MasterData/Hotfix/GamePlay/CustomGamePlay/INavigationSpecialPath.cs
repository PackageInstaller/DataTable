using CSnap.Math;

namespace CustomGamePlay;

public interface INavigationSpecialPath : INavigationPath
{
	float MaxTraverserNum { get; }

	float CurrentTraverserNum { get; }

	float3 Start { get; }

	float3 End { get; }

	ENavigationSpecialPathType SpecialPathType { get; }

	ENavigationLinkTraverseType LinkTraverseType { get; }

	bool Traverse(INavigationSpecialPathTraverser traverser);

	bool EndTraverse(INavigationSpecialPathTraverser traverser);
}
