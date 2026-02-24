using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SumRootToLeaf
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1);
            root.left = new TreeNode(0);
            root.right = new TreeNode(1);
            root.left.left = new TreeNode(0);
            root.left.right = new TreeNode(1);
            root.right.right = new TreeNode(0);
            root.right.left = new TreeNode(1);

            treetoleaf obj = new treetoleaf();

            obj.SumRootToLeaf(root);

            Console.Read();

        }
    }
}
