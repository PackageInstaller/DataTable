using CSnap.Core;
using Entitas;

namespace CSnap.Client;

public class VirtualMeshLoader : AssetLogicLoader
{
	protected string virtualMeshName;

	protected SocketFindFactory transformSocketFinder;

	protected Entity entity;

	protected World world;

	public VirtualMeshLoader(Entity inEntity, World inWorld, string inVirtualMeshName, SocketFindFactory inSocketFindFactory)
	{
		entity = inEntity;
		world = inWorld;
		virtualMeshName = inVirtualMeshName;
		transformSocketFinder = inSocketFindFactory;
	}

	public void BeginLoadVirtualMesh()
	{
	}
}
