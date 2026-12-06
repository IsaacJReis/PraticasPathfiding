using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Node : MonoBehaviour
{
    public static event Action<Node> OnClicked = delegate { };

    public Vector3 Position => transform.position;
    public IEnumerable<Node> Neighbors => neighbors;

    HashSet<Node> neighbors = new HashSet<Node>();

    void OnMouseDown()
    {
        OnClicked(this);
        transform.DOPunchScale(Vector3.one * 1.1f, 0.175f);
    }

    void OnDrawGizmos()
    {
        foreach (var node in neighbors)
        {
            if (node != null)
                Debug.DrawLine(Position, node.Position, Color.green);
        }
    }

    void Start()
    {
        var collider = GetComponent<Collider2D>();
        if (collider == null) return;

        var nodes = FindObjectsOfType<Node>();
        var hits = new RaycastHit2D[1];

        foreach (var node in nodes)
        {
            if (node == this) continue;

            var direction = node.Position - this.Position;
            
            // O SEU CÓDIGO ORIGINAL QUE FUNCIONAVA:
            collider.Raycast(direction, hits);
            
            foreach (var hit in hits)
            {
                if (hit.collider == null) continue;
                if (hit.collider.TryGetComponent<Node>(out var hitNode))
                {
                    neighbors.Add(hitNode);
                }
            }
        }

        var textComponent = GetComponentInChildren<Text>();
        if (textComponent != null) textComponent.text = name;
    }
}