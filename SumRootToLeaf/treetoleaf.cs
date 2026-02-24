using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SumRootToLeaf
{
    public class treetoleaf
    {
        public int SumRootToLeaf(TreeNode root)
        {

            List<double> binaryNums = new List<double>();
            string tempBin = "";
            treverseTree(root, tempBin, binaryNums);

            double sum = binaryNums.Sum();


            return (int)sum;
        }

        public void treverseTree(TreeNode root,string tempBin, List<double> binaryNums)
        {
            if (root == null) return;

            
            tempBin = tempBin + root.val.ToString();

            treverseTree(root.left, tempBin, binaryNums);

            treverseTree(root.right, tempBin, binaryNums);

            if(root.left == null && root.right == null) {
                double sum = 0;
                for (int i = 0; i < tempBin.Length; i++)
                {
                    double num = Math.Pow(2, tempBin.Length - i - 1) * double.Parse(tempBin[i].ToString());
                    sum += num;
                }
                binaryNums.Add(sum);
            }

            
        }
    }
}
