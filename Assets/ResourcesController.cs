using System.Collections.Generic;
using UnityEngine;

public enum ResourceType
{
    Money, Wood, Brick, Food
}

public class ResourcesController : MonoBehaviour
{
    private Dictionary<ResourceType, int> _resources;


    public void RemoveResources(ResourceType type, int count)
    {
        _resources[type] -= count;
    }

    public void AddResources(ResourceType type, int count)
    {
        _resources[type] += count;
    }

    public bool IsResourceEnough(ResourceType type, int count)
    {
        return _resources[type] >= count;
    }

    public bool IsResourcesEnough(ResourcesRequirements requirements)
    {
        foreach (var requirement in requirements.Requirements)
        {
            if (IsResourceEnough(requirement.Key, requirement.Value) == false) return false;
        }
        return true;
    }

    public bool RemoveResources(ResourcesRequirements requirements)
    {
        foreach (var requirement in requirements.Requirements)
        {
            RemoveResources(requirement.Key, requirement.Value);
        }
        return true;
    }
}
